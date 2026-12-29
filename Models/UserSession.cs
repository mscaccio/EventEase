namespace EventEase.Models;

public class UserSession
{
    public Guid SessionId { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
}