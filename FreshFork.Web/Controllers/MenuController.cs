using FreshFork.Web.Data;
using FreshFork.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreshFork.Web.Controllers;

public class MenuController : Controller
{
    private readonly ApplicationDbContext _db;

    public MenuController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q, int? categoryId, string? veg)
    {
        IQueryable<Models.FoodItem> query = _db.FoodItems
            .Where(f => f.IsAvailable)
            .Include(f => f.Category);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(f => EF.Functions.Like(f.Name, $"%{term}%")
                                  || (f.Description != null && EF.Functions.Like(f.Description, $"%{term}%")));
        }

        if (categoryId.HasValue)
            query = query.Where(f => f.CategoryId == categoryId.Value);

        if (string.Equals(veg, "veg", StringComparison.OrdinalIgnoreCase))
            query = query.Where(f => f.IsVeg);
        else if (string.Equals(veg, "nonveg", StringComparison.OrdinalIgnoreCase))
            query = query.Where(f => !f.IsVeg);

        var vm = new MenuViewModel
        {
            Categories = await _db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync(),
            Items = await query.OrderBy(f => f.Category!.DisplayOrder).ThenBy(f => f.Name).ToListAsync(),
            SearchTerm = q,
            CategoryId = categoryId,
            VegFilter = veg
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await _db.FoodItems.Include(f => f.Category).FirstOrDefaultAsync(f => f.Id == id);
        if (item is null) return NotFound();
        return View(item);
    }
}