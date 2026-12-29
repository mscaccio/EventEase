using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using EventEase;
using EventEase.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddSingleton<EventService>();
builder.Services.AddSingleton<UserSessionService>();
builder.Services.AddSingleton<AttendanceService>();

var host = builder.Build();

var userSessionService =
    host.Services.GetRequiredService<UserSessionService>();

await userSessionService.InitializeAsync();

var attendanceService =
    host.Services.GetRequiredService<AttendanceService>();

await attendanceService.InitializeAsync();

await host.RunAsync();