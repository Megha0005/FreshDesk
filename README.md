# FreshDesk

FreshDesk is a support ticket management solution built with ASP.NET Core Web API and C#. It separates contact management, ticket management, and gateway responsibilities into three projects.

The solution is organized around a microservices-style architecture. Each API can be built and run separately, while the gateway provides a central entry point for client requests.

## Table of Contents

- [Project Overview](#project-overview)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Technologies Used](#technologies-used)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Running in Visual Studio](#running-in-visual-studio)
- [Running from the Terminal](#running-from-the-terminal)
- [Testing the APIs](#testing-the-apis)
- [Configuration](#configuration)
- [Troubleshooting](#troubleshooting)
- [Git Workflow](#git-workflow)
- [Security Notes](#security-notes)
- [Future Improvements](#future-improvements)
- [Repository](#repository)

## Project Overview

FreshDesk is organized into three services:

| Project | Responsibility |
|---|---|
| `Contacts.Api` | Handles contact-related API requests. |
| `Tickets.Api` | Handles support ticket-related API requests. |
| `Gateway` | Acts as the central entry point for requests routed to the APIs. |

Separating these responsibilities makes it easier to work on each project independently and troubleshoot issues service by service.

## Architecture

```text
                  Client
                    |
                    v
                 Gateway
                    |
          +---------+---------+
          |                   |
          v                   v
     Contacts.Api         Tickets.Api
```

### Request Flow

1. A client sends an HTTP request to the gateway.
2. The gateway routes the request to the appropriate API.
3. The API processes the request.
4. The response is returned to the client through the gateway.

The exact routes depend on the gateway configuration and the endpoints defined in each API.

## Project Structure

```text
FreshDesk/
├── Contacts.Api/
│   └── Contacts API project files
├── Tickets.Api/
│   └── Tickets API project files
├── Gateway/
│   └── Gateway project files
├── FreshDesk.slnx
├── .gitignore
└── README.md
```

- `FreshDesk.slnx` — Visual Studio solution file containing the projects.
- `.gitignore` — Excludes generated files and local settings from Git.
- `README.md` — Project documentation and setup instructions.

## Technologies Used

- **C#** — Application programming language
- **ASP.NET Core Web API** — Framework for building HTTP APIs
- **.NET** — Runtime and SDK for building and running the projects
- **REST-style APIs** — HTTP-based communication
- **Visual Studio** — Development and debugging
- **Git and GitHub** — Version control and repository hosting

## Prerequisites

Install the following before running the solution:

1. **.NET SDK** — Install the SDK compatible with the target framework in the `.csproj` files.
2. **Visual Studio** — Install the ASP.NET and web development workload if using Visual Studio.
3. **Git** — Required to clone the repository and push changes.

Check your installations:

```powershell
dotnet --version
git --version
```

To see all installed .NET SDKs:

```powershell
dotnet --list-sdks
```

## Getting Started

### 1. Clone the Repository

Open PowerShell or a terminal and run:

```powershell
git clone https://github.com/Megha0005/FreshDesk.git
cd FreshDesk
```

### 2. Restore Dependencies

Run this command from the folder containing `FreshDesk.slnx`:

```powershell
dotnet restore FreshDesk.slnx
```

### 3. Build the Solution

```powershell
dotnet build FreshDesk.slnx
```

Check the build output for errors. A successful build should report `0 Error(s)`.

## Running in Visual Studio

1. Open `FreshDesk.slnx`.
2. Wait for NuGet package restoration to finish.
3. Press **Ctrl + Shift + B** to build the solution.
4. Right-click the solution in Solution Explorer and open **Configure Startup Projects** or **Properties**, depending on your Visual Studio version.
5. Select the multiple startup projects option.
6. Set `Contacts.Api`, `Tickets.Api`, and `Gateway` to **Start**.
7. If startup ordering is available, start the APIs before the gateway.
8. Press **F5** to debug or **Ctrl + F5** to run without debugging.

To stop the running projects, press **Shift + F5**.

## Running from the Terminal

Open three terminal windows in the solution folder.

### Terminal 1 — Contacts API

```powershell
dotnet run --project Contacts.Api
```

### Terminal 2 — Tickets API

```powershell
dotnet run --project Tickets.Api
```

### Terminal 3 — Gateway

```powershell
dotnet run --project Gateway
```

Keep the terminals open while the services are running.

Look for the following message in each terminal:

```text
Now listening on: <service-url>
```

Use the URLs printed in your own terminal. Ports can differ depending on the launch settings and environment.

To stop a service, press **Ctrl + C** in its terminal.

## Testing the APIs

You can test the endpoints using:

- Postman
- Visual Studio `.http` files, if available
- Swagger UI, if enabled in the project
- `curl`

### Test an Endpoint Directly

1. Start the relevant API.
2. Find its listening URL in the terminal.
3. Check the controller or endpoint definitions for the route and HTTP method.
4. Send a request using Postman or another HTTP client.

For example, replace the placeholders below with an actual URL and route:

```powershell
curl.exe -i "https://localhost:<port>/<route>"
```

### Test Through the Gateway

1. Confirm both APIs are running.
2. Start the gateway.
3. Check the gateway's route configuration.
4. Send a request to the gateway URL using a configured route.
5. Compare the response with the direct API response if troubleshooting.

### Swagger

If Swagger is configured and enabled, open the Swagger URL shown by the application or check the project's Swagger configuration. Swagger may be available only in the Development environment.

## Configuration

Check the configuration files in each project before starting the services.

Common files to review include:

- `appsettings.json`
- `appsettings.Development.json`, if present
- `Properties/launchSettings.json`, if present
- Gateway routing configuration
- `Program.cs`

Make sure the gateway's downstream URLs match the addresses used by `Contacts.Api` and `Tickets.Api`.

If you change a service port, update any gateway configuration that points to that port.

Do not commit passwords, API keys, tokens, or private connection strings. Use environment variables or .NET User Secrets for local secrets.

## Troubleshooting

### Build Failed: File Is Being Used by Another Process

This can happen when a running API locks its executable.

1. Stop debugging with **Shift + F5**.
2. Stop any `dotnet run` terminals with **Ctrl + C**.
3. In Visual Studio, select **Build → Clean Solution**.
4. Select **Build → Rebuild Solution**.

If the named application processes are still running, stop them from PowerShell:

```powershell
Get-Process -Name "Contacts.Api","Tickets.Api","Gateway" -ErrorAction SilentlyContinue | Stop-Process
```

Then rebuild:

```powershell
dotnet build FreshDesk.slnx
```

### NuGet Restore Errors

Try restoring packages again:

```powershell
dotnet restore FreshDesk.slnx
dotnet build FreshDesk.slnx
```

Check your internet connection and installed SDK if restore still fails.

### Gateway Cannot Reach an API

- Confirm the downstream API is running.
- Check the configured URL, port, and HTTP or HTTPS scheme.
- Test the API directly before testing through the gateway.
- Check the gateway terminal for routing or connection errors.

### HTTPS Certificate Error

For a local ASP.NET Core development certificate, run:

```powershell
dotnet dev-certs https --trust
```

Restart the service and try again.

### Port Already in Use

Stop the other process using the port or change the service's launch settings. If you change the port, update the gateway's downstream URL as needed.

## Git Workflow

### Check Repository Status

```powershell
git status
```

### Commit and Push Changes

```powershell
git add .
git status
git commit -m "Describe your changes"
git push
```

Review the staged files before committing. Generated folders such as `bin`, `obj`, and `.vs` should not be included.

### Check the Remote

```powershell
git remote -v
```

The expected repository URL is:

```text
https://github.com/Megha0005/FreshDesk.git
```

### If Git Rejects a Push

Check your status first:

```powershell
git status
```

If your working tree is clean and the remote branch contains changes you want to keep, pull them before pushing:

```powershell
git pull --no-rebase origin main
```

If Git reports a conflict, resolve the affected files before committing and pushing. Avoid force-pushing to bypass a rejection.

## Security Notes

- Keep secrets out of source control.
- Do not commit generated build output.
- Use HTTPS for deployed services.
- Validate incoming API requests.
- Review configuration before deploying outside a local development environment.

## Future Improvements

Possible next steps for the project:

- Add authentication and authorization.
- Add automated unit and integration tests.
- Add centralized logging and request tracing.
- Add health-check endpoints.
- Add Docker support for local service orchestration.
- Configure a CI pipeline to build and test pull requests.

These are suggested improvements, not a list of confirmed implemented features.

## Repository

[FreshDesk on GitHub](https://github.com/Megha0005/FreshDesk)
