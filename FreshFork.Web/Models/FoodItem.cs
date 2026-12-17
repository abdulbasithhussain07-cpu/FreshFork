using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreshFork.Web.Models;

public class FoodItem
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(600)]
    public string? Description { get; set; }

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    public bool IsVeg { get; set; }

    public bool IsAvailable { get; set; } = true;

    public bool IsPopular { get; set; }

    public bool IsSpecial { get; set; }

    [StringLength(300)]
    public string ImageUrl { get; set; } = "/images/foods/fallback.svg";

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [NotMapped]
    public string ImagePath =>
        string.IsNullOrWhiteSpace(ImageUrl) ? "/images/foods/fallback.svg" : ImageUrl;
}