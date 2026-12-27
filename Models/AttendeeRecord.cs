namespace EventEase.Models;

public class AttendeeRecord
{
    public Guid RegistrationId { get; set; } = Guid.NewGuid();
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int TicketCount { get; set; } = 1;
    public DateTime RegisteredAt { get; set; } = DateTime.Now;
    public bool IsCheckedIn { get; set; }
    public DateTime? CheckedInAt { get; set; }
}
