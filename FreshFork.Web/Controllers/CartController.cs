using FreshFork.Web.Data;
using FreshFork.Web.Extensions;
using Microsoft.AspNetCore.Http.Extensions;
using FreshFork.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreshFork.Web.Controllers;

public class CartController : Controller
{
    private readonly ApplicationDbContext _db;

    public CartController(ApplicationDbContext db) => _db = db;

    public IActionResult Index() => View(HttpContext.Session.GetCart());

    [HttpPost]
    public async Task<IActionResult> Add(int foodItemId, int quantity = 1)
    {
        var food = await _db.FoodItems.FirstOrDefaultAsync(f => f.Id == foodItemId);
        if (food is null) return NotFound();
        if (!food.IsAvailable)
        {
            TempData["CartMessage"] = $"Sorry, {food.Name} is currently unavailable.";
            return RedirectToAction("Index", "Menu");
        }

        var cart = HttpContext.Session.GetCart();
        cart.AddOrUpdate(food, quantity <= 0 ? 1 : quantity);
        HttpContext.Session.SetCart(cart);

        TempData["CartMessage"] = $"{food.Name} added to cart.";
        var returnUrl = Request.Headers["Referer"].ToString();
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Menu");
    }

    [HttpPost]
    public IActionResult Update(int foodItemId, int quantity)
    {
        var cart = HttpContext.Session.GetCart();
        cart.SetQuantity(foodItemId, quantity);
        HttpContext.Session.SetCart(cart);

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
            Request.ContentType?.Contains("application/json") == true)
        {
            return Json(new { count = cart.Count, subtotal = cart.Subtotal, total = cart.Total });
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int foodItemId)
    {
        var cart = HttpContext.Session.GetCart();
        cart.Remove(foodItemId);
        HttpContext.Session.SetCart(cart);
        TempData["CartMessage"] = "Item removed from cart.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Clear()
    {
        var cart = HttpContext.Session.GetCart();
        cart.Clear();
        HttpContext.Session.SetCart(cart);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>JSON endpoint used by the navbar cart badge.</summary>
    [HttpGet]
    public IActionResult Count() => Json(new { count = HttpContext.Session.GetCart().Count });
}