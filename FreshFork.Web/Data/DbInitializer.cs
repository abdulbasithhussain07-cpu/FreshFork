using FreshFork.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshFork.Web.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext db, IWebHostEnvironment env)
    {
        db.Database.Migrate();

        var duplicateBiryani = db.FoodItems
            .Where(f => f.Name == "Vegetable Biryani")
            .ToList();

        foreach (var food in duplicateBiryani)
            food.IsAvailable = false;

        if (duplicateBiryani.Count > 0)
            db.SaveChanges();

        var duplicateFries = db.FoodItems
            .Where(f => f.Name == "French Fries" && f.Category != null && f.Category.Slug == "snacks")
            .ToList();

        foreach (var food in duplicateFries)
            food.IsAvailable = false;

        if (duplicateFries.Count > 0)
            db.SaveChanges();

        var duplicateVegFriedRice = db.FoodItems
            .Where(f => f.Name == "Veg Fried Rice" && f.Category != null && f.Category.Slug == "north-indian")
            .ToList();

        foreach (var food in duplicateVegFriedRice)
            food.IsAvailable = false;

        if (duplicateVegFriedRice.Count > 0)
            db.SaveChanges();

        var imageOverrides = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Onion Dosa"] = "/images/foods/onion-dosa.jpg",
            ["Rava Dosa"] = "/images/foods/rava-dosa.jpg",
            ["Uttapam"] = "/images/foods/uttapam.jpg",
            ["Chole Bhature"] = "/images/foods/chole-bhature.jpg",
            ["Garlic Naan"] = "/images/foods/garlic-naan.jpg",
            ["Veg Fried Rice"] = "/images/foods/veg-fried-rice.jpg",
            ["Vegetable Biryani"] = "/images/foods/vegetable-biryani.jpg",
            ["Chicken Fried Rice"] = "/images/foods/chicken-fried-rice.jpg",
            ["Chicken Noodles"] = "/images/foods/chicken-noodles.jpg",
            ["Chilli Chicken"] = "/images/foods/chilli-chicken.jpg",
            ["Paneer Manchurian"] = "/images/foods/paneer-manchurian.jpg",
            ["Schezwan Fried Rice"] = "/images/foods/schezwan-fried-rice.jpg",
            ["Palak Paneer"] = "/images/foods/palak-paneer.jpg",
            ["Paneer Butter Masala"] = "/images/foods/paneer-butter-masala.jpg",
            ["Spring Rolls"] = "/images/foods/spring-rolls.jpg",
            ["Gobi Manchurian"] = "/images/foods/gobi-manchurian.jpg",
            ["Ghee Idli"] = "/images/foods/ghee-idli.jpg",
            ["Ghee Roast"] = "/images/foods/ghee-roast.jpg",
            ["Masala Dosa"] = "/images/foods/masala-dosa.jpg",
            ["Mini Tiffin"] = "/images/foods/mini-tiffin.jpg",
            ["Plain Dosa"] = "/images/foods/plain-dosa.jpg",
            ["Veg Noodles"] = "/images/foods/veg-noodles.jpg",
            ["Chicken 65 Biriyani"] = "/images/foods/chicken-65-biriyani.jpg",
            ["Chicken Biriyani"] = "/images/foods/chicken-biriyani.jpg",
            ["Egg Biriyani"] = "/images/foods/egg-biriyani.jpg",
            ["Hyderabadi Biriyani"] = "/images/foods/hyderabadi-biriyani.jpg",
            ["Mutton Biriyani"] = "/images/foods/mutton-biriyani.jpg",
            ["Veg Biriyani"] = "/images/foods/veg-biriyani.jpg",
            ["Cheese Burger"] = "/images/foods/cheese-burger.jpg",
            ["Chicken Burger"] = "/images/foods/chicken-burger.jpg",
            ["Chicken Nuggets"] = "/images/foods/chicken-nuggets.jpg",
            ["Chicken Pizza"] = "/images/foods/chicken-pizza.jpg",
            ["French Fries"] = "/images/foods/french-fries.jpg",
            ["Grilled Chicken"] = "/images/foods/grilled-chicken.jpg",
            ["Sandwich"] = "/images/foods/sandwich.jpg",
            ["Shawarma"] = "/images/foods/shawarma.jpg",
            ["Sambar Vada"] = "/images/foods/sambar-vada.png",
            ["Parrota"] = "/images/foods/parrotta.png",
            ["Kothu Parrota"] = "/images/foods/kothu-parrota.png",
            ["Podi Dosa"] = "/images/foods/podi-dosa.png",
            ["Pongal"] = "/images/foods/pongal.png",
            ["Poori Masala"] = "/images/foods/poori-masala.png",
            ["Butter Naan"] = "/images/foods/butter-naan.png",
            ["Chapati"] = "/images/foods/chapati.png",
            ["Kulfi"] = "/images/foods/kulfi.png",
            ["Chicken Mandi"] = "/images/foods/chicken-mandi.png",
            ["Mutton Mandi"] = "/images/foods/mutton-mandi.png",
            ["Veg Burger"] = "/images/foods/veg-burger.png",
            ["Veg Pizza"] = "/images/foods/veg-pizza.png",
            ["Bajji"] = "/images/foods/bajji.png",
            ["Chicken 65"] = "/images/foods/chicken-65.png",
            ["Chicken Lollipop"] = "/images/foods/chicken-lollipop.png",
            ["Onion Pakoda"] = "/images/foods/onion-pakoda.png",
            ["Popcorn"] = "/images/foods/popcorn.png",
            ["Puffs"] = "/images/foods/puffs.png",
            ["Samosa"] = "/images/foods/samosa.png",
            ["Brownie"] = "/images/foods/brownie.png",
            ["Chocolate Cake"] = "/images/foods/chocolate-cake.png",
            ["Falooda"] = "/images/foods/falooda.png",
            ["Fruit Salad"] = "/images/foods/fruit-salad.png",
            ["Gulab Jamun"] = "/images/foods/gulab-jamun.png",
            ["Ice Cream"] = "/images/foods/ice-cream.png",
            ["Apple Juice"] = "/images/foods/apple-juice.png",
            ["Badam Milk"] = "/images/foods/badam-milk.png",
            ["Cold Coffee"] = "/images/foods/cold-coffee.png",
            ["Fresh Lime Juice"] = "/images/foods/fresh-lime-juice.png",
            ["Mango Juice"] = "/images/foods/mango-juice.png",
            ["Milkshake"] = "/images/foods/milkshake.png",
            ["Orange Juice"] = "/images/foods/orange-juice.png",
            ["Rose Milk"] = "/images/foods/rose-milk.png",
            ["Soft Drinks"] = "/images/foods/soft-drinks.png",
            ["Water Bottle"] = "/images/foods/water-bottle.png",
            ["Tea"] = "/images/foods/tea.png"
        };

        var imageChanged = false;
        foreach (var food in db.FoodItems)
        {
            if (imageOverrides.TryGetValue(food.Name, out var imageUrl) && food.ImageUrl != imageUrl)
            {
                food.ImageUrl = imageUrl;
                imageChanged = true;
            }
        }
        if (imageChanged)
            db.SaveChanges();

        if (db.Categories.Any())
        {
            var existingCategoryBySlug = db.Categories.ToDictionary(c => c.Slug);
            var newFoods = SeedData.Foods.Where(seed =>
                seed.Name is "Chicken Mandi" or "Mutton Mandi" or "Tea");
            var foodAdded = false;

            foreach (var seed in newFoods)
            {
                var category = existingCategoryBySlug[seed.CategorySlug];
                if (db.FoodItems.Any(food => food.Name == seed.Name && food.CategoryId == category.Id))
                    continue;

                db.FoodItems.Add(new FoodItem
                {
                    Name = seed.Name,
                    Description = seed.Description,
                    Price = seed.Price,
                    IsVeg = seed.IsVeg,
                    IsPopular = seed.IsPopular,
                    IsSpecial = seed.IsSpecial,
                    IsAvailable = true,
                    CategoryId = category.Id,
                    ImageUrl = imageOverrides[seed.Name]
                });
                foodAdded = true;
            }

            if (foodAdded)
                db.SaveChanges();

            return; // Already seeded
        }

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