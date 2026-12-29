using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    private readonly List<Event> _events =
        [
            new Event
            {
                Id = 1,
                Name = "Corporate Technology Conference",
                Date = new DateTime(2027, 3, 15),
                Location = "Sydney, Australia"
            },
            new Event
            {
                Id = 2,
                Name = "Business Networking Summit",
                Date = new DateTime(2027, 4, 10),
                Location = "Melbourne, Australia"
            },
            new Event
            {
                Id = 3,
                Name = "Annual Charity Gala",
                Date = new DateTime(2027, 5, 22),
                Location = "Brisbane, Australia"
            },
            new Event
            {
                Id = 4,
                Name = "Software Engineering Conference",
                Date = new DateTime(2027, 6, 12),
                Location = "São Paulo, Brazil"
            },
            new Event
            {
                Id = 5,
                Name = "Innovation and Entrepreneurship Summit",
                Date = new DateTime(2027, 6, 18),
                Location = "San Francisco, United States"
            },
            new Event
            {
                Id = 6,
                Name = "International Music Festival",
                Date = new DateTime(2027, 6, 25),
                Location = "London, United Kingdom"
            },
            new Event
            {
                Id = 7,
                Name = "Digital Marketing Conference",
                Date = new DateTime(2027, 7, 10),
                Location = "Toronto, Canada"
            },
            new Event
            {
                Id = 8,
                Name = "Cloud Computing Summit",
                Date = new DateTime(2027, 7, 18),
                Location = "Singapore, Singapore"
            },
            new Event
            {
                Id = 9,
                Name = "International Food and Wine Festival",
                Date = new DateTime(2027, 7, 25),
                Location = "Paris, France"
            },
            new Event
            {
                Id = 10,
                Name = "Artificial Intelligence Conference",
                Date = new DateTime(2027, 8, 5),
                Location = "Tokyo, Japan"
            },
            new Event
            {
                Id = 11,
                Name = "Leadership and Management Forum",
                Date = new DateTime(2027, 8, 12),
                Location = "Berlin, Germany"
            },
            new Event
            {
                Id = 12,
                Name = "International Business Expo",
                Date = new DateTime(2027, 8, 20),
                Location = "Dubai, United Arab Emirates"
            },
            new Event
            {
                Id = 13,
                Name = "Cybersecurity Conference",
                Date = new DateTime(2027, 9, 8),
                Location = "Tel Aviv, Israel"
            },
            new Event
            {
                Id = 14,
                Name = "Startup Investment Forum",
                Date = new DateTime(2027, 9, 15),
                Location = "Bengaluru, India"
            },
            new Event
            {
                Id = 15,
                Name = "International Arts and Culture Festival",
                Date = new DateTime(2027, 10, 12),
                Location = "Barcelona, Spain"
            },
            new Event
            {
                Id = 16,
                Name = "Software Architecture Summit",
                Date = new DateTime(2027, 10, 19),
                Location = "Amsterdam, Netherlands"
            },
            new Event
            {
                Id = 17,
                Name = "Sustainable Business Conference",
                Date = new DateTime(2027, 11, 26),
                Location = "Cape Town, South Africa"
            },
            new Event
            {
                Id = 18,
                Name = "Global Networking Gala",
                Date = new DateTime(2027, 12, 10),
                Location = "Buenos Aires, Argentina"
            }
        ];

    public IReadOnlyList<Event> GetEvents()
    {
        return _events
            .Where(e => e is not null && e.IsValid())
            .ToList()
            .AsReadOnly();
    }

    public Event? GetEventById(int id)
    {
        return _events.FirstOrDefault(e =>
            e is not null
            && e.Id == id
            && e.IsValid());
    }
}