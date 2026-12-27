namespace EventEase.Services;

/// <summary>
/// Tracks the active user's session state across EventEase pages,
/// including profile identity, session start time, and registered event IDs.
/// </summary>
public class UserSessionService
{
    public string UserName { get; private set; } = string.Empty;
    public string UserEmail { get; private set; } = string.Empty;
    public DateTime? SessionStartedAt { get; private set; }
    public bool IsSignedIn => !string.IsNullOrWhiteSpace(UserEmail);

    private readonly HashSet<int> _registeredEventIds = new();
    public IReadOnlyCollection<int> RegisteredEventIds => _registeredEventIds;

    public event Action? OnSessionChanged;

    public void StartOrUpdateSession(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        UserName = fullName.Trim();
        UserEmail = email.Trim();
        SessionStartedAt ??= DateTime.Now;
        OnSessionChanged?.Invoke();
    }

    public void RecordRegistration(int eventId)
    {
        if (eventId > 0)
        {
            _registeredEventIds.Add(eventId);
            OnSessionChanged?.Invoke();
        }
    }

    public bool HasRegisteredFor(int eventId) => _registeredEventIds.Contains(eventId);

    public void ClearSession()
    {
        UserName = string.Empty;
        UserEmail = string.Empty;
        SessionStartedAt = null;
        _registeredEventIds.Clear();
        OnSessionChanged?.Invoke();
    }
}
