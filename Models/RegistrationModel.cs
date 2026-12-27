using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class RegistrationModel
{
    public int EventId { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 80 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    public string? PhoneNumber { get; set; }

    [Range(1, 10, ErrorMessage = "You may reserve between 1 and 10 tickets.")]
    public int TicketCount { get; set; } = 1;

    [StringLength(250, ErrorMessage = "Dietary or accessibility notes cannot exceed 250 characters.")]
    public string? Notes { get; set; }
}
