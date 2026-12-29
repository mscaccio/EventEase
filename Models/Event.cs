namespace EventEase.Models;

public class Event
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public string Location { get; set; } = string.Empty;

    public bool IsValid()
    {
        return Id > 0
            && !string.IsNullOrWhiteSpace(Name)
            && Date != default
            && !string.IsNullOrWhiteSpace(Location);
    }
}