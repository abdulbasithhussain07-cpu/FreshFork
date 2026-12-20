using System.Diagnostics;
using FreshFork.Web.Data;
using FreshFork.Web.Models;
using FreshFork.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreshFork.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            Categories = await _db.Categories
                .Include(c => c.Foods)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync(),
            PopularItems = await _db.FoodItems
                .Include(f => f.Category)
                .Where(f => f.IsPopular && f.IsAvailable)
                .Take(8)
                .ToListAsync(),
            Specials = await _db.FoodItems
                .Include(f => f.Category)
                .Where(f => f.IsSpecial && f.IsAvailable)
                .Take(4)
                .ToListAsync(),
            BestSellers = await _db.FoodItems
                .Include(f => f.Category)
                .Include(f => f.OrderItems)
                .Where(f => f.IsAvailable)
                .OrderByDescending(f => f.OrderItems.Sum(i => (int?)i.Quantity) ?? 0)
                .ThenByDescending(f => f.IsPopular)
                .Take(8)
                .ToListAsync()
        };
        return View(vm);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}