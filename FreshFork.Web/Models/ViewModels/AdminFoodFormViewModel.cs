using System.ComponentModel.DataAnnotations;

namespace FreshFork.Web.Models.ViewModels;

public class AdminFoodFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(600)]
    public string? Description { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Enter a valid price.")]
    public decimal Price { get; set; }

    [Display(Name = "Vegetarian")]
    public bool IsVeg { get; set; } = true;

    [Display(Name = "Available")]
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Popular")]
    public bool IsPopular { get; set; }

    [Display(Name = "Today's Special")]
    public bool IsSpecial { get; set; }

    [Required(ErrorMessage = "Category is required.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();

    public string? CurrentImageUrl { get; set; }

    [Display(Name = "Food Image")]
    public IFormFile? ImageFile { get; set; }
}