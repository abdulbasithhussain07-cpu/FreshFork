namespace FreshFork.Web.Models;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int? FoodItemId { get; set; }
    public FoodItem? FoodItem { get; set; }

    // Snapshot fields so history stays correct even if the food item changes later.
    public string FoodName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string? ImageUrl { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}