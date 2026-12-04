# Aditya Events Management System

A full-stack event discovery, registration, waitlist, and reporting platform for Aditya Events Pvt Ltd.

## Stack

- ASP.NET Core 8 Web API with Clean Architecture, Identity/JWT, EF Core, and SQL Server
- React 18, TypeScript, Vite, React Router, Axios
- xUnit/Moq/FluentAssertions and Vitest/React Testing Library
- Serilog, Application Insights, Swagger, and `/health`
- GitHub Actions workflows for CI and Azure App Service deployment

## Features

- Role-based access for SuperAdmin, EventOrganiser, and Participant
- Event lifecycle, ownership enforcement, search, filters, pagination, and capacity validation
- Duplicate booking prevention, serializable booking transactions, rowversion concurrency, waitlisting, and automatic promotion
- Profile/password reset, user activation/role management, booking history, dashboard reports, participant lists, and CSV export

## Quick start

Requirements: .NET 8 SDK, Node 20+, and SQL Server. Backend projects are under `backend/`; the React app is under `frontend/`. See [architecture](docs/architecture.md) and [Azure deployment](docs/azure-deployment.md) for configuration details. This repository is a starter implementation: generate and commit the EF migration using the command below before relying on startup migrations.

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=AdityaEvents;User Id=sa;Password=<local-secret>;TrustServerCertificate=True"
$env:Jwt__Key = "<at-least-32-random-characters-from-a-secret-store>"
$env:SeedAdmin__Email = "admin@example.com"
$env:SeedAdmin__Password = "<strong-secret-password>"
dotnet ef migrations add InitialCreate --project backend/EventManagement.Infrastructure --startup-project backend/EventManagement.API
dotnet run --project backend/EventManagement.API
```

In another terminal:

```powershell
cd frontend/EventManagement.Web
npm install
$env:VITE_API_URL = "http://localhost:5000/api"
npm run dev
```

The API Swagger UI is at `/swagger` in Development. The SPA dev server defaults to `http://localhost:5173`. The Axios client appends `/v1` to `VITE_API_URL`; every API route except register, login, password recovery, and `/health` requires authentication.

## Verification

```powershell
dotnet test EventManagement.sln
cd frontend/EventManagement.Web
npm test
npm run build
```

## API and architecture

See [API endpoint reference](docs/api-endpoints.md), [architecture notes](docs/architecture.md), and [ER diagram](docs/erd.md).

## Configuration

Never commit real JWT keys, database credentials, or seeded admin passwords. Configure with .NET user secrets locally and App Service settings/Key Vault in Azure. `Jwt__Key` must be a secret of at least 32 characters or the API fails at startup. `SeedAdmin` is disabled when its credentials are absent; Development sample events are seeded when the SuperAdmin exists. The email adapter logs reset instructions; replace it with a provider-backed implementation for production delivery. Notifications are persisted in the `Notifications` table and logged.
