using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AmbaSoap.Models;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Please enter your name")]
    [StringLength(80)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please enter a mobile number")]
    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit Indian mobile number")]
    [Display(Name = "Mobile number")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Please enter your email")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your address")]
    [StringLength(250)]
    [Display(Name = "Delivery address")]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "Please enter your city")]
    public string City { get; set; } = "";

    [Required(ErrorMessage = "Please enter your PIN code")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "PIN code must be 6 digits")]
    [Display(Name = "PIN code")]
    public string Pincode { get; set; } = "";

    [Display(Name = "Payment method")]
    public string PaymentMethod { get; set; } = "Cash on Delivery";

    // Read-only data shown beside the form (never bound or validated from the request)
    [ValidateNever]
    public List<CartItem> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Shipping { get; set; }
    public decimal Total { get; set; }
}

public class Order
{
    public string OrderNumber { get; set; } = "";
    public DateTime PlacedOn { get; set; } = DateTime.Now;
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string Pincode { get; set; } = "";
    public string PaymentMethod { get; set; } = "";
    public List<CartItem> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Shipping { get; set; }
    public decimal Total { get; set; }
}
