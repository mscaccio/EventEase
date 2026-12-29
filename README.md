# EventEase

EventEase is a Blazor WebAssembly application for browsing corporate and social events, registering participants, and tracking attendance. It was developed as part of the Microsoft Full-Stack Developer Professional Certificate on Coursera.

## Features

- Browse events with names, dates, and locations using reusable event cards.
- Navigate between event listings, event details, and registration pages.
- Register participants using a form with name and email validation.
- Prevent duplicate registrations for the same event and email address.
- Maintain user session information and prefill subsequent registration forms.
- Track registrations and mark or undo participant attendance.
- Display registration and attendance totals.
- Handle invalid event data and unknown event routes gracefully.
- Paginate event listings with up to 12 events per page.
- Support responsive desktop and mobile layouts.

## Technology stack

- .NET 10 and C#
- Blazor WebAssembly Standalone
- Razor components
- Bootstrap, HTML and CSS
- JavaScript interop and Web Storage API

## Project structure overview

```text
EventEase/
├── Components/
│   └── EventCard.razor
├── Layout/
├── Models/
│   ├── Event.cs
│   ├── EventRegistration.cs
│   ├── RegistrationModel.cs
│   └── UserSession.cs
├── Pages/
│   ├── Home.razor
│   ├── Events.razor
│   ├── EventDetails.razor
│   ├── Registration.razor
│   ├── Attendance.razor
│   ├── Attendance.razor.css
│   └── NotFound.razor
├── Services/
│   ├── EventService.cs
│   ├── UserSessionService.cs
│   └── AttendanceService.cs
├── wwwroot/
│   ├── js/
│   │   └── storage.js
│   └── index.html
├── App.razor
├── _Imports.razor
├── Program.cs
├── EventEase.csproj
└── README.md
```

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A modern web browser
- [Visual Studio Code](https://code.visualstudio.com/) with C# Dev Kit (recommended)

### Run locally

Clone or download this repository, then open a terminal in the directory containing `EventEase.csproj`.

```bash
dotnet restore
dotnet build
dotnet run
```

Open the local URL displayed in the terminal.

For development with Hot Reload support, use:

```bash
dotnet watch
```

## Application routes

| Route | Description |
| --- | --- |
| `/` | Home page |
| `/events` | Paginated event listing |
| `/events/{id}` | Event details |
| `/events/{id}/register` | Event registration |
| `/attendance` | Registration and attendance tracker |

Event IDs must be integers. Unknown event IDs display an event-not-found message.

## Architecture and state management

The application runs entirely in the browser. Razor components and pages use dependency injection to access singleton services responsible for event data, user sessions, and attendance records.

| Data | Storage | Purpose |
| --- | --- | --- |
| Events | In-memory collection | Predefined sample events |
| User session | `sessionStorage` | Retains session information across page refreshes within the browser tab |
| Registrations and attendance | `localStorage` | Retains participant records and attendance status across browser sessions |

JavaScript interop connects the C# services to browser storage. Registration forms use two-way data binding and data annotation validation.

## Testing and optimisation

Manual functional testing covered event navigation, invalid event data, registration validation, duplicate registration prevention, session continuity, attendance updates, responsive layouts, and regression scenarios.

Pagination was functionally tested with temporary datasets of 100, 1,000 and 10,000 events, with a maximum of 12 event cards rendered per page.

NuGet dependency checks reported no known vulnerabilities from the configured package source at the time of review.

## Release build

Generate the deployable static files locally:

```bash
dotnet publish --configuration Release
```

The published application is available in:

```text
bin/Release/net10.0/publish/wwwroot/
```

The release build was verified locally. When deploying to a static hosting service, configure SPA fallback routing to `index.html` to support direct navigation and page refreshes.

## AI-assisted development

ChatGPT was used as a programming assistant throughout the three course activities:

1. **Foundational development:** planned the application structure, created reusable components, implemented data binding and configured navigation.
2. **Debugging and optimisation:** reviewed validation, handled invalid data and routes, introduced pagination, and prepared functional test scenarios.
3. **Comprehensive development:** implemented browser-based session management, registration persistence, attendance tracking, responsive layouts, dependency review, and release build verification.

## Limitations

EventEase is an educational client-side application that uses browser-based storage. It does not include a backend API, database, authentication, authorisation, or shared multi-user storage. Data is stored locally and is not synchronised across devices. Use fictional participant information when testing.
