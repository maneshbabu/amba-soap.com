using System.ComponentModel.DataAnnotations;

namespace AmbaSoap.Models;

public class ContactMessage
{
    [Required(ErrorMessage = "Please enter your name")]
    [StringLength(80)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Please enter your email")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter a subject")]
    [StringLength(120)]
    public string Subject { get; set; } = "";

    [Required(ErrorMessage = "Please write your message")]
    [StringLength(1500)]
    public string Message { get; set; } = "";

    public DateTime ReceivedOn { get; set; } = DateTime.Now;
}
