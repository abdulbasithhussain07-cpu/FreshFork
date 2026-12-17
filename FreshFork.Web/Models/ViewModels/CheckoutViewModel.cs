using System.ComponentModel.DataAnnotations;

namespace FreshFork.Web.Models.ViewModels;

public class CheckoutViewModel
{
    public Cart Cart { get; set; } = new();

    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(120)]
    [Display(Name = "Full Name")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your phone number.")]
    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit Indian mobile number.")]
    [Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your delivery address.")]
    [StringLength(400, MinimumLength = 10, ErrorMessage = "Enter a complete address (at least 10 characters).")]
    [Display(Name = "Delivery Address")]
    public string DeliveryAddress { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Order Notes (optional)")]
    public string? Notes { get; set; }
}