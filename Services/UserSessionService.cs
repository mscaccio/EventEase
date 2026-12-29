using System.Text.Json;
using EventEase.Models;
using Microsoft.JSInterop;

namespace EventEase.Services;

public class UserSessionService
{
    private const string StorageKey = "eventease.userSession";

    private readonly IJSRuntime _jsRuntime;

    public UserSession CurrentSession { get; private set; } = new();

    public UserSessionService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        var json = await _jsRuntime.InvokeAsync<string?>(
            "eventEaseStorage.getSession",
            StorageKey);

        if (!string.IsNullOrWhiteSpace(json))
        {
            try
            {
                CurrentSession =
                    JsonSerializer.Deserialize<UserSession>(json)
                    ?? new UserSession();
            }
            catch (JsonException)
            {
                CurrentSession = new UserSession();
            }
        }

        await SaveSessionAsync();
    }

    public async Task UpdateUserAsync(string name, string email)
    {
        CurrentSession.Name = name.Trim();
        CurrentSession.Email = email.Trim();

        await SaveSessionAsync();
    }

    public async Task ClearSessionAsync()
    {
        CurrentSession = new UserSession();

        await SaveSessionAsync();
    }

    private async Task SaveSessionAsync()
    {
        var json = JsonSerializer.Serialize(CurrentSession);

        await _jsRuntime.InvokeVoidAsync(
            "eventEaseStorage.setSession",
            StorageKey,
            json);
    }
}