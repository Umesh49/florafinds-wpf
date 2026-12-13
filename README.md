# FloraFinds (C# WPF)

Desktop volunteer and client gardening care matching application built with C# and WPF (.NET 8 Windows).

## Tech Stack

- C# (.NET 8 Windows)
- WPF / XAML

## Key Features

- Split-screen login module and admin registration
- Admin dashboard with icon navigation for volunteer, client, matching, scheduling, feedback, and visit history views
- Client and volunteer registration with regex input validation
- Client-volunteer matching, visit scheduling, feedback tracking, and visit history management
- Object-oriented models (`Admin`, `Client`, `Volunteer`, `Feedback`, `Schedule_Visit`)

## Running Locally

1. Open `FloraFinds.sln` in Visual Studio 2022 (with the **.NET desktop development** workload), or run from CLI on Windows with the .NET 8 SDK installed:

```bash
dotnet build FloraFinds.sln
dotnet run --project FloraFinds.csproj
```
