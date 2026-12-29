namespace EventEase.Models;

public class EventRegistration
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public int EventId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public bool HasAttended { get; set; }
}