using FreshFork.Web.Data;
using FreshFork.Web.Extensions;
using Microsoft.AspNetCore.Http.Extensions;
using FreshFork.Web.Models;
using FreshFork.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace FreshFork.Web.Controllers;

public class OrdersController : Controller
{
    private const string MyOrdersSessionKey = "FreshForkMyOrders";

    private readonly ApplicationDbContext _db;

    public OrdersController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public IActionResult Checkout()
    {
        var cart = HttpContext.Session.GetCart();
        if (cart.Items.Count == 0)
        {
            TempData["CartMessage"] = "Your cart is empty. Add something tasty first!";
            return RedirectToAction("Index", "Cart");
        }
        return View(new CheckoutViewModel { Cart = cart });
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = HttpContext.Session.GetCart();
        if (cart.Items.Count == 0)
        {
            TempData["CartMessage"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }
        if (!ModelState.IsValid)
        {
            model.Cart = cart;
            return View(model);
        }

        // Validate that all cart items are still orderable at current prices.
        var ids = cart.Items.Select(i => i.FoodItemId).ToList();
        var foods = await _db.FoodItems.Where(f => ids.Contains(f.Id)).ToListAsync();

        foreach (var item in cart.Items)
        {
            var food = foods.FirstOrDefault(f => f.Id == item.FoodItemId);
            if (food is null || !food.IsAvailable)
            {
                TempData["CartMessage"] = $"{item.Name} is no longer available. Please update your cart.";
                return RedirectToAction("Index", "Cart");
            }
        }

        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == model.PhoneNumber.Trim());
        if (customer is null)
        {
            customer = new Customer
            {
                Name = model.CustomerName.Trim(),
                PhoneNumber = model.PhoneNumber.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
        }
        else
        {
            customer.Name = model.CustomerName.Trim();
        }

        var order = new Order
        {
            OrderNumber = GenerateOrderNumber(),
            Customer = customer,
            PlacedAt = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            Subtotal = cart.Subtotal,
            TaxAmount = cart.TaxAmount,
            DeliveryCharge = cart.DeliveryCharge,
            TotalAmount = cart.Total,
            DeliveryAddress = model.DeliveryAddress.Trim(),
            Notes = model.Notes
        };

        foreach (var item in cart.Items)
        {
            var food = foods.First(f => f.Id == item.FoodItemId);
            order.Items.Add(new OrderItem
            {
                FoodItem = food,
                FoodName = food.Name,
                UnitPrice = food.Price,
                Quantity = item.Quantity,
                ImageUrl = food.ImagePath
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Remember this order in the session so "My Orders" works without login.
        var myOrders = HttpContext.Session.GetString(MyOrdersSessionKey) is { } s
            ? s.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
            : new List<string>();
        myOrders.Add(order.OrderNumber);
        HttpContext.Session.SetString(MyOrdersSessionKey, string.Join(',', myOrders.TakeLast(20)));

        cart.Clear();
        HttpContext.Session.SetCart(cart);

        return RedirectToAction(nameof(Confirmation), new { orderNumber = order.OrderNumber });
    }

    public async Task<IActionResult> Confirmation(string orderNumber)
    {
        var order = await LoadOrder(orderNumber);
        if (order is null) return NotFound();
        return View(order);
    }

    public async Task<IActionResult> Details(string orderNumber)
    {
        var order = await LoadOrder(orderNumber);
        if (order is null) return NotFound();
        return View(order);
    }

    public async Task<IActionResult> History(string? lookupNumber, string? lookupPhone)
    {
        List<Order> orders = new();

        if (!string.IsNullOrWhiteSpace(lookupNumber) && !string.IsNullOrWhiteSpace(lookupPhone))
        {
            var order = await _db.Orders
                .Include(o => o.Items)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderNumber == lookupNumber.Trim()
                                          && o.Customer!.PhoneNumber == lookupPhone.Trim());
            if (order is not null)
                return View(new List<Order> { order });
            ViewData["LookupError"] = "No order found for that order number and phone combination.";
        }

        var numbers = HttpContext.Session.GetString(MyOrdersSessionKey);
        if (!string.IsNullOrEmpty(numbers))
        {
            var wanted = numbers.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
            orders = await _db.Orders
                .Include(o => o.Items)
                .Include(o => o.Customer)
                .Where(o => wanted.Contains(o.OrderNumber))
                .OrderByDescending(o => o.PlacedAt)
                .ToListAsync();
        }

        return View(orders);
    }

    private async Task<Order?> LoadOrder(string? orderNumber)
    {
        if (string.IsNullOrWhiteSpace(orderNumber)) return null;
        return await _db.Orders
            .Include(o => o.Items)
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber.Trim());
    }

    private string GenerateOrderNumber()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        string suffix;
        do
        {
            var bytes = RandomNumberGenerator.GetBytes(5);
            suffix = new string(bytes.Select(b => chars[b % chars.Length]).ToArray());
        }
        while (_db.Orders.Any(o => o.OrderNumber == $"FF-{suffix}"));

        return $"FF-{suffix}";
    }
}