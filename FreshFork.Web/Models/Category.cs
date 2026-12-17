using System.ComponentModel.DataAnnotations;

namespace FreshFork.Web.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(300)]
    public string? Icon { get; set; }

    public int DisplayOrder { get; set; }

    public ICollection<FoodItem> Foods { get; set; } = new List<FoodItem>();
}