# IncidentMind

A lightweight incident management web app built with ASP.NET Core (.NET 9), SQLite, and optional AI-powered analysis via OpenAI.

## Features

- **Dashboard** – Open incident count, severity breakdown, most impacted service, and live incident list
- **Incidents** – Create, view, edit incidents with severity, status, service link, and lifecycle timestamps (acknowledged, mitigated, resolved)
- **Timeline** – Add events (notes, status changes) to incidents
- **AI analysis** – Optional OpenAI-based summary, root cause, and next actions (configure API key in `appsettings.json`)
- **Services** – Manage services and link them to incidents
- **Filtering** – Search incidents by title/key, severity, status, and service

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

## Quick start

```bash
# Clone the repo (or navigate to the project folder)
cd IncidentMind

# Restore packages
dotnet restore

# Run the web app
dotnet run --project src/IncidentMind.Web/IncidentMind.Web.csproj
```

Then open **http://127.0.0.1:5000** in your browser.

To use a different port or HTTPS, edit `src/IncidentMind.Web/Properties/launchSettings.json`.

## Project structure

```
IncidentMind/
├── src/
│   ├── IncidentMind.Core/          # Entities, enums, interfaces
│   ├── IncidentMind.Infrastructure/ # EF Core, SQLite, repositories, AI service
│   └── IncidentMind.Web/            # ASP.NET Core MVC app, views, controllers
├── IncidentMind.slnx
└── README.md
```

## Configuration

- **Database** – SQLite; file path in `appsettings.json` under `ConnectionStrings:DefaultConnection` (default: `Data Source=IncidentMind.db` in the Web project folder).
- **OpenAI (optional)** – In `appsettings.json`, set `OpenAI:ApiKey` to enable “Run AI analysis” on incident details. Leave empty for placeholder text.

## Pushing to your Git account

1. Create a new repository on GitHub (or your Git host) — do **not** initialize with a README if you already have one locally.

2. From the project root:

   ```bash
   cd /path/to/IncidentMind
   git init
   git add .
   git commit -m "Initial commit: IncidentMind incident management app"
   git branch -M main
   git remote add origin https://github.com/YOUR_USERNAME/IncidentMind.git
   git push -u origin main
   ```

   Replace `YOUR_USERNAME` and `IncidentMind` with your GitHub username and repo name. Use the repo URL from your host (e.g. GitHub, GitLab) if different.

3. If the repo already exists and you’re adding this code:

   ```bash
   git remote add origin https://github.com/YOUR_USERNAME/IncidentMind.git
   git push -u origin main
   ```

## License

Use as you like for your own projects.
