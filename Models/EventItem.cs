using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class EventItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Event name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Event name must be between 3 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Event date is required.")]
    public DateTime Date { get; set; } = DateTime.Today.AddDays(7);

    [Required(ErrorMessage = "Event location is required.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Location must be between 2 and 120 characters.")]
    public string Location { get; set; } = string.Empty;

    public string Category { get; set; } = "Corporate";

    public string Description { get; set; } = string.Empty;

    [Range(1, 5000, ErrorMessage = "Capacity must be between 1 and 5,000.")]
    public int Capacity { get; set; } = 100;
}
