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
    public async Task<IActionResult> Checkout()
    {
        var cart = HttpContext.Session.GetCart();
        if (cart.Items.Count == 0)
        {
            TempData["CartMessage"] = "Your cart is empty. Add something tasty first!";
            return RedirectToAction("Index", "Cart");
        }

        var model = new CheckoutViewModel { Cart = cart };
        if (int.TryParse(HttpContext.Session.GetString(CustomerController.CustomerIdSessionKey), out var customerId))
        {
            var customer = await _db.Customers.FindAsync(customerId);
            if (customer is not null)
            {
                model.CustomerName = customer.Name;
                model.PhoneNumber = customer.PhoneNumber;
            }
            else
            {
                HttpContext.Session.Remove(CustomerController.CustomerIdSessionKey);
            }
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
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

        Customer? customer;
        if (int.TryParse(HttpContext.Session.GetString(CustomerController.CustomerIdSessionKey), out var customerId))
        {
            customer = await _db.Customers.FindAsync(customerId);
            if (customer is null)
            {
                HttpContext.Session.Remove(CustomerController.CustomerIdSessionKey);
                return RedirectToAction("Login", "Customer", new { returnUrl = Url.Action(nameof(Checkout)) });
            }
            customer.Name = model.CustomerName.Trim();
        }
        else
        {
            var phoneNumber = model.PhoneNumber.Trim();
            customer = await _db.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phoneNumber);
            if (customer?.PasswordHash != null)
            {
                TempData["CartMessage"] = "This phone number belongs to a customer account. Please sign in before placing the order.";
                return RedirectToAction("Login", "Customer", new { returnUrl = Url.Action(nameof(Checkout)) });
            }
            if (customer is null)
            {
                customer = new Customer
                {
                    Name = model.CustomerName.Trim(),
                    PhoneNumber = phoneNumber,
                    CreatedAt = DateTime.UtcNow
                };
                _db.Customers.Add(customer);
                await _db.SaveChangesAsync();
            }
            else
            {
                customer.Name = model.CustomerName.Trim();
            }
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
        if (int.TryParse(HttpContext.Session.GetString(CustomerController.CustomerIdSessionKey), out _))
            return RedirectToAction(nameof(CustomerController.Orders), "Customer");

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

        var order = await _db.Orders
            .Include(o => o.Items)
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber.Trim());

        if (order is null)
            return null;

        if (int.TryParse(HttpContext.Session.GetString(CustomerController.CustomerIdSessionKey), out var customerId))
            return order.CustomerId == customerId ? order : null;

        var myOrders = HttpContext.Session.GetString(MyOrdersSessionKey);
        return myOrders?.Split(',', StringSplitOptions.RemoveEmptyEntries).Contains(order.OrderNumber) == true
            ? order
            : null;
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