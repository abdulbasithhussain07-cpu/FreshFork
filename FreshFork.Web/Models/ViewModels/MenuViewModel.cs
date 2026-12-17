namespace FreshFork.Web.Models.ViewModels;

public class MenuViewModel
{
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    public IReadOnlyList<FoodItem> Items { get; set; } = Array.Empty<FoodItem>();
    public string? SearchTerm { get; set; }
    public int? CategoryId { get; set; }
    public string? VegFilter { get; set; } // "veg", "nonveg" or null
}