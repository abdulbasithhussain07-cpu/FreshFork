using FreshFork.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshFork.Web.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext db, IWebHostEnvironment env)
    {
        db.Database.Migrate();

        if (db.Categories.Any())
            return; // Already seeded

        var categories = SeedData.Categories
            .Select((c, i) => new Category
            {
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                Icon = c.Icon,
                DisplayOrder = i + 1
            })
            .ToList();

        db.Categories.AddRange(categories);

        var categoryBySlug = categories.ToDictionary(c => c.Slug);

        // A few sourced images have extensions that differ from the default slug scheme.
        var imageOverrides = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Shawarma"] = "/images/foods/shawarma.png"
        };

        var foods = SeedData.Foods.Select(seed => new FoodItem
        {
            Name = seed.Name,
            Description = seed.Description,
            Price = seed.Price,
            IsVeg = seed.IsVeg,
            IsPopular = seed.IsPopular,
            IsSpecial = seed.IsSpecial,
            IsAvailable = true,
            Category = categoryBySlug[seed.CategorySlug],
            ImageUrl = imageOverrides.TryGetValue(seed.Name, out var overridePath)
                ? overridePath
                : $"/images/foods/{SeedData.Slugify(seed.Name)}.jpg"
        }).ToList();

        db.FoodItems.AddRange(foods);
        db.SaveChanges();
    }
}