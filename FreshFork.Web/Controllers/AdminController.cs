using FreshFork.Web.Data;
using FreshFork.Web.Filters;
using FreshFork.Web.Models;
using FreshFork.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreshFork.Web.Controllers;

[AdminAuth]
public class AdminController : Controller
{
    private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxImageBytes = 5 * 1024 * 1024; // 5 MB

    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;
    private readonly ILogger<AdminController> _logger;

    public AdminController(ApplicationDbContext db, IWebHostEnvironment env,
        IConfiguration config, ILogger<AdminController> logger)
    {
        _db = db;
        _env = env;
        _config = config;
        _logger = logger;
    }

    // ---------------- Login / Logout ----------------

    [HttpGet]
    [IgnoreAdminAuth]
    public IActionResult Login(string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [IgnoreAdminAuth]
    public IActionResult Login(string password, string? returnUrl)
    {
        var configured = _config["AppSettings:AdminPassword"];
        if (!string.IsNullOrEmpty(configured) && password == configured)
        {
            Response.Cookies.Append(AdminAuthFilter.CookieName,
                AdminAuthFilter.ComputeToken(configured),
                new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Lax, IsEssential = true });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction(nameof(Dashboard));
        }

        ModelState.AddModelError(string.Empty, "Incorrect password. Please try again.");
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(AdminAuthFilter.CookieName);
        return RedirectToAction(nameof(Login));
    }

    // ---------------- Dashboard ----------------

    public IActionResult Index() => RedirectToAction(nameof(Dashboard));

    public async Task<IActionResult> Dashboard()
    {
        ViewData["TotalOrders"] = await _db.Orders.CountAsync();
        ViewData["TotalFoods"] = await _db.FoodItems.CountAsync();
        ViewData["TotalCustomers"] = await _db.Customers.CountAsync();
        ViewData["TotalRevenue"] = await _db.Orders
            .Where(o => o.Status != OrderStatus.Cancelled)
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
        ViewData["PendingOrders"] = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
        ViewData["RecentOrders"] = await _db.Orders
            .Include(o => o.Customer)
            .OrderByDescending(o => o.PlacedAt)
            .Take(8)
            .ToListAsync();
        return View();
    }

    // ---------------- Food management ----------------

    public async Task<IActionResult> Foods(string? q)
    {
        IQueryable<FoodItem> query = _db.FoodItems.Include(f => f.Category);
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(f => EF.Functions.Like(f.Name, $"%{q.Trim()}%"));

        ViewData["Q"] = q;
        return View(await query.OrderBy(f => f.Category!.DisplayOrder).ThenBy(f => f.Name).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        var vm = new AdminFoodFormViewModel
        {
            Categories = await LoadCategories()
        };
        return View("FoodForm", vm);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var food = await _db.FoodItems.FirstOrDefaultAsync(f => f.Id == id);
        if (food is null) return NotFound();

        var vm = new AdminFoodFormViewModel
        {
            Id = food.Id,
            Name = food.Name,
            Description = food.Description,
            Price = food.Price,
            IsVeg = food.IsVeg,
            IsAvailable = food.IsAvailable,
            IsPopular = food.IsPopular,
            IsSpecial = food.IsSpecial,
            CategoryId = food.CategoryId,
            CurrentImageUrl = food.ImageUrl,
            Categories = await LoadCategories()
        };
        return View("FoodForm", vm);
    }

    [HttpPost]
    public async Task<IActionResult> Save(AdminFoodFormViewModel vm)
    {
        vm.Categories = await LoadCategories();
        if (!ModelState.IsValid)
            return View("FoodForm", vm);

        FoodItem food;
        if (vm.Id == 0)
        {
            food = new FoodItem();
            _db.FoodItems.Add(food);
        }
        else
        {
            var existing = await _db.FoodItems.FirstOrDefaultAsync(f => f.Id == vm.Id);
            if (existing is null) return NotFound();
            food = existing;
        }

        food.Name = vm.Name.Trim();
        food.Description = vm.Description?.Trim();
        food.Price = vm.Price;
        food.IsVeg = vm.IsVeg;
        food.IsAvailable = vm.IsAvailable;
        food.IsPopular = vm.IsPopular;
        food.IsSpecial = vm.IsSpecial;
        food.CategoryId = vm.CategoryId;

        if (vm.ImageFile is { Length: > 0 })
        {
            var saved = await SaveImageAsync(vm.ImageFile);
            if (saved is null)
            {
                ModelState.AddModelError(nameof(vm.ImageFile),
                    "Only JPG, PNG or WEBP images up to 5 MB are allowed.");
                return View("FoodForm", vm);
            }
            // Remove previous uploaded image if replaced.
            DeleteUploadedImage(food.ImageUrl);
            food.ImageUrl = saved;
        }

        await _db.SaveChangesAsync();
        TempData["AdminMessage"] = vm.Id == 0
            ? $"{food.Name} added to the menu."
            : $"{food.Name} updated.";
        return RedirectToAction(nameof(Foods));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var food = await _db.FoodItems.FirstOrDefaultAsync(f => f.Id == id);
        if (food is null) return NotFound();
        return View(food);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var food = await _db.FoodItems.FirstOrDefaultAsync(f => f.Id == id);
        if (food is null) return NotFound();

        var hasOrders = await _db.OrderItems.AnyAsync(i => i.FoodItemId == id);
        if (hasOrders)
        {
            // Keep order history intact: mark unavailable instead of deleting.
            food.IsAvailable = false;
            TempData["AdminMessage"] = $"{food.Name} has past orders, so it was marked unavailable instead of deleted.";
        }
        else
        {
            DeleteUploadedImage(food.ImageUrl);
            _db.FoodItems.Remove(food);
            TempData["AdminMessage"] = $"{food.Name} deleted from the menu.";
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Foods));
    }

    // ---------------- Category management ----------------

    public async Task<IActionResult> Categories()
        => View(await _db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(string name, string? description, int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["AdminMessage"] = "Category name is required.";
            return RedirectToAction(nameof(Categories));
        }

        var slug = SeedData.Slugify(name);
        if (string.IsNullOrEmpty(slug)) slug = "cat-" + DateTime.UtcNow.Ticks;
        if (await _db.Categories.AnyAsync(c => c.Slug == slug))
            slug = $"{slug}-{DateTime.UtcNow.Ticks % 10000}";

        var nextOrder = displayOrder;
        if (nextOrder == 0)
        {
            var maxOrder = await _db.Categories.AnyAsync()
                ? await _db.Categories.MaxAsync(c => (int?)c.DisplayOrder) ?? 0
                : 0;
            nextOrder = maxOrder + 1;
        }

        _db.Categories.Add(new Category
        {
            Name = name.Trim(),
            Slug = slug,
            Description = description?.Trim(),
            DisplayOrder = nextOrder
        });
        await _db.SaveChangesAsync();
        TempData["AdminMessage"] = $"Category '{name}' created.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _db.Categories
            .Include(c => c.Foods)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (category is null) return NotFound();

        if (category.Foods.Any())
            TempData["AdminMessage"] = $"Cannot delete '{category.Name}' — it still has food items.";
        else
        {
            _db.Categories.Remove(category);
            TempData["AdminMessage"] = $"Category '{category.Name}' deleted.";
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Categories));
    }

    // ---------------- Order management ----------------

    public async Task<IActionResult> Orders(string? status)
    {
        IQueryable<Order> query = _db.Orders.Include(o => o.Customer).Include(o => o.Items);
        if (EnumOrderStatus(status) is { } s)
            query = query.Where(o => o.Status == s);

        ViewData["StatusFilter"] = status;
        return View(await query.OrderByDescending(o => o.PlacedAt).ToListAsync());
    }

    public async Task<IActionResult> OrderDetails(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(int id, OrderStatus status)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        order.Status = status;
        await _db.SaveChangesAsync();
        TempData["AdminMessage"] = $"Order {order.OrderNumber} marked as {status}.";
        return RedirectToAction(nameof(OrderDetails), new { id });
    }

    // ---------------- Helpers ----------------

    private async Task<IReadOnlyList<Category>> LoadCategories()
        => await _db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();

    private async Task<string?> SaveImageAsync(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedImageExtensions.Contains(ext) || file.Length > MaxImageBytes)
            return null;

        var folder = Path.Combine(_env.WebRootPath, "images", "uploads");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var path = Path.Combine(folder, fileName);
        await using (var stream = System.IO.File.Create(path))
        {
            await file.CopyToAsync(stream);
        }
        return $"/images/uploads/{fileName}";
    }

    private void DeleteUploadedImage(string? imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl) || !imageUrl.StartsWith("/images/uploads/", StringComparison.Ordinal))
            return; // Never delete seeded images.

        var path = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        try
        {
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }
        catch (IOException ex)
        {
            _logger.LogWarning(ex, "Could not delete uploaded image {Path}", path);
        }
    }

    private static OrderStatus? EnumOrderStatus(string? value) =>
        Enum.TryParse<OrderStatus>(value, ignoreCase: true, out var s) ? s : null;
}