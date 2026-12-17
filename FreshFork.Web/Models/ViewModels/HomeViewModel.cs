namespace FreshFork.Web.Models.ViewModels;

public class HomeViewModel
{
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    public IReadOnlyList<FoodItem> PopularItems { get; set; } = Array.Empty<FoodItem>();
    public IReadOnlyList<FoodItem> Specials { get; set; } = Array.Empty<FoodItem>();
    public IReadOnlyList<FoodItem> BestSellers { get; set; } = Array.Empty<FoodItem>();
}