using System.Text.Json;
using EventEase.Models;
using Microsoft.JSInterop;

namespace EventEase.Services;

public class AttendanceService
{
    private const string StorageKey = "eventease.registrations";

    private readonly IJSRuntime _jsRuntime;
    private readonly EventService _eventService;

    private List<EventRegistration> _registrations = [];

    public AttendanceService(
        IJSRuntime jsRuntime,
        EventService eventService)
    {
        _jsRuntime = jsRuntime;
        _eventService = eventService;
    }

    public async Task InitializeAsync()
    {
        var json = await _jsRuntime.InvokeAsync<string?>(
            "eventEaseStorage.getLocal",
            StorageKey);

        if (!string.IsNullOrWhiteSpace(json))
        {
            try
            {
                _registrations =
                    JsonSerializer.Deserialize<List<EventRegistration>>(json)
                    ?? [];
            }
            catch (JsonException)
            {
                _registrations = [];
            }
        }
    }

    public IReadOnlyList<EventRegistration> GetRegistrations()
    {
        return _registrations.AsReadOnly();
    }

    public IReadOnlyList<EventRegistration> GetRegistrationsByEvent(int eventId)
    {
        return _registrations
            .Where(r => r.EventId == eventId)
            .ToList()
            .AsReadOnly();
    }

    public bool IsRegistered(int eventId, string email)
    {
        return _registrations.Any(r =>
            r.EventId == eventId &&
            string.Equals(
                r.Email,
                email.Trim(),
                StringComparison.OrdinalIgnoreCase));
    }

    public async Task<bool> RegisterAsync(
        int eventId,
        RegistrationModel registration)
    {
        if (_eventService.GetEventById(eventId) is null ||
            IsRegistered(eventId, registration.Email))
        {
            return false;
        }

        var record = new EventRegistration
        {
            EventId = eventId,
            Name = registration.Name.Trim(),
            Email = registration.Email.Trim()
        };

        _registrations.Add(record);

        try
        {
            await SaveAsync();
        }
        catch
        {
            _registrations.Remove(record);
            throw;
        }

        return true;
    }

    public async Task<bool> UpdateAttendanceAsync(
        Guid registrationId,
        bool hasAttended)
    {
        var registration = _registrations.FirstOrDefault(
            r => r.Id == registrationId);

        if (registration is null)
        {
            return false;
        }

        var previousStatus = registration.HasAttended;

        registration.HasAttended = hasAttended;

        try
        {
            await SaveAsync();
        }
        catch
        {
            registration.HasAttended = previousStatus;
            throw;
        }

        return true;
    }

    private async Task SaveAsync()
    {
        var json = JsonSerializer.Serialize(_registrations);

        await _jsRuntime.InvokeVoidAsync(
            "eventEaseStorage.setLocal",
            StorageKey,
            json);
    }
}