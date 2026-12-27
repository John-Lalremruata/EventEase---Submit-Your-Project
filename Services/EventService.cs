using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Manages EventEase events, registrations, and attendance tracking.
/// Includes input validation guards and change notifications for reactive UI updates.
/// </summary>
public class EventService
{
    private readonly List<EventItem> _events;
    private readonly List<AttendeeRecord> _attendees;

    public event Action? OnChange;

    public EventService()
    {
        _events = new List<EventItem>
        {
            new()
            {
                Id = 1,
                Name = "Annual Tech Leadership Summit",
                Date = DateTime.Today.AddDays(14),
                Location = "Seattle Convention Center, WA",
                Category = "Corporate",
                Description = "Keynotes, architecture panels, and networking for engineering leaders and enterprise architects.",
                Capacity = 250
            },
            new()
            {
                Id = 2,
                Name = "Cloud & AI Developer Workshop",
                Date = DateTime.Today.AddDays(21),
                Location = "Austin Innovation Hub, TX",
                Category = "Workshop",
                Description = "Hands-on lab building modern Blazor, .NET, and Copilot-assisted cloud applications.",
                Capacity = 80
            },
            new()
            {
                Id = 3,
                Name = "Spring Charity Gala & Auction",
                Date = DateTime.Today.AddDays(30),
                Location = "Grand Harbor Ballroom, Chicago, IL",
                Category = "Social",
                Description = "An evening of dining, live music, and fundraising supporting local STEM education programs.",
                Capacity = 180
            },
            new()
            {
                Id = 4,
                Name = "Product Design Systems Forum",
                Date = DateTime.Today.AddDays(38),
                Location = "San Francisco Design Center, CA",
                Category = "Conference",
                Description = "Deep dives into accessible component libraries, responsive UI patterns, and design tokens.",
                Capacity = 150
            },
            new()
            {
                Id = 5,
                Name = "Executive Networking Mixer",
                Date = DateTime.Today.AddDays(45),
                Location = "Midtown Sky Lounge, New York, NY",
                Category = "Social",
                Description = "Curated evening mixer connecting founders, product managers, and technology investors.",
                Capacity = 120
            },
            new()
            {
                Id = 6,
                Name = "Cybersecurity & Zero-Trust Bootcamp",
                Date = DateTime.Today.AddDays(52),
                Location = "Virtual / Live Stream",
                Category = "Workshop",
                Description = "Practical security training covering authentication, identity governance, and threat modeling.",
                Capacity = 300
            }
        };

        // Pre-seeded sample attendees so the Attendance Tracker works out of the box
        _attendees = new List<AttendeeRecord>
        {
            new()
            {
                EventId = 1,
                EventName = "Annual Tech Leadership Summit",
                FullName = "Maya Patel",
                Email = "maya.patel@example.com",
                TicketCount = 1,
                RegisteredAt = DateTime.Now.AddDays(-3),
                IsCheckedIn = true,
                CheckedInAt = DateTime.Now.AddHours(-2)
            },
            new()
            {
                EventId = 1,
                EventName = "Annual Tech Leadership Summit",
                FullName = "Daniel Brooks",
                Email = "d.brooks@example.com",
                TicketCount = 2,
                RegisteredAt = DateTime.Now.AddDays(-2),
                IsCheckedIn = false
            },
            new()
            {
                EventId = 2,
                EventName = "Cloud & AI Developer Workshop",
                FullName = "Sofia Ramirez",
                Email = "sofia.ramirez@example.com",
                TicketCount = 1,
                RegisteredAt = DateTime.Now.AddDays(-1),
                IsCheckedIn = true,
                CheckedInAt = DateTime.Now.AddHours(-1)
            }
        };
    }

    public IReadOnlyList<EventItem> GetEvents() => _events;

    public EventItem? GetEventById(int id)
    {
        if (id <= 0) return null;
        return _events.FirstOrDefault(e => e.Id == id);
    }

    public bool UpdateEvent(EventItem updated)
    {
        if (updated is null || string.IsNullOrWhiteSpace(updated.Name) || string.IsNullOrWhiteSpace(updated.Location))
        {
            return false;
        }

        var existing = _events.FirstOrDefault(e => e.Id == updated.Id);
        if (existing is null) return false;

        existing.Name = updated.Name.Trim();
        existing.Date = updated.Date;
        existing.Location = updated.Location.Trim();
        existing.Category = string.IsNullOrWhiteSpace(updated.Category) ? existing.Category : updated.Category.Trim();
        existing.Description = updated.Description?.Trim() ?? string.Empty;

        NotifyStateChanged();
        return true;
    }

    public int GetRegisteredSeatCount(int eventId) =>
        _attendees.Where(a => a.EventId == eventId).Sum(a => a.TicketCount);

    public IReadOnlyList<AttendeeRecord> GetAttendees(int? eventId = null)
    {
        if (eventId is null or <= 0)
        {
            return _attendees.OrderByDescending(a => a.RegisteredAt).ToList();
        }

        return _attendees
            .Where(a => a.EventId == eventId.Value)
            .OrderByDescending(a => a.RegisteredAt)
            .ToList();
    }

    public (bool Success, string Message, AttendeeRecord? Record) RegisterAttendee(RegistrationModel registration)
    {
        var ev = GetEventById(registration.EventId);
        if (ev is null)
        {
            return (false, "The selected event does not exist.", null);
        }

        var normalizedEmail = registration.Email.Trim().ToLowerInvariant();
        var alreadyRegistered = _attendees.Any(a =>
            a.EventId == ev.Id &&
            a.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase));

        if (alreadyRegistered)
        {
            return (false, "This email address is already registered for this event.", null);
        }

        var currentSeats = GetRegisteredSeatCount(ev.Id);
        if (currentSeats + registration.TicketCount > ev.Capacity)
        {
            var remaining = Math.Max(0, ev.Capacity - currentSeats);
            return (false, $"Not enough seats remaining. Only {remaining} seat(s) available.", null);
        }

        var record = new AttendeeRecord
        {
            EventId = ev.Id,
            EventName = ev.Name,
            FullName = registration.FullName.Trim(),
            Email = registration.Email.Trim(),
            TicketCount = registration.TicketCount,
            RegisteredAt = DateTime.Now,
            IsCheckedIn = false
        };

        _attendees.Add(record);
        NotifyStateChanged();
        return (true, $"Successfully registered {record.FullName} for {ev.Name}.", record);
    }

    public bool ToggleCheckIn(Guid registrationId)
    {
        var attendee = _attendees.FirstOrDefault(a => a.RegistrationId == registrationId);
        if (attendee is null) return false;

        attendee.IsCheckedIn = !attendee.IsCheckedIn;
        attendee.CheckedInAt = attendee.IsCheckedIn ? DateTime.Now : null;
        NotifyStateChanged();
        return true;
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
