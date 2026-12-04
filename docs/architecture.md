# Architecture

The solution follows Clean Architecture. `EventManagement.Domain` contains entities, enums, lifecycle rules, and exceptions. `EventManagement.Application` defines request/response DTOs, validators, service contracts, repositories, and use cases. `EventManagement.Infrastructure` owns EF Core, SQL Server, Identity persistence, repository implementations, and logging notification/email adapters. `EventManagement.API` composes dependencies and exposes versioned `/api/v1` HTTP endpoints. The React SPA talks to the API through Axios.

```mermaid
flowchart LR
  Web[React SPA] --> API[ASP.NET Core API]
  API --> App[Application]
  App --> Domain[Domain]
  Infra[Infrastructure] --> App
  Infra --> Domain
  API --> Infra
  Infra --> SQL[(Azure SQL / SQL Server)]
```

Booking requests run in a serializable database transaction. The event rowversion is configured as an EF concurrency token, while a filtered unique index rejects a second non-cancelled `(EventId, UserId)` booking. On a concurrency or constraint conflict, the request returns a retryable client error. Canceling a confirmed booking promotes the earliest waitlisted booking in the same unit of work. The initial migration source is not checked in yet; generate it before enabling startup migrations.

Passwords use ASP.NET Core Identity. Access tokens are signed JWTs with role claims. Configure signing keys and database credentials with user secrets, environment variables, or Azure Key Vault. The `/health` endpoint includes a database readiness check. Serilog writes structured console logs; Application Insights telemetry is enabled when its connection string is configured.

## Run locally

1. Install .NET 8 SDK, Node 20+, and SQL Server (or use the compose file).
2. Set `ConnectionStrings__DefaultConnection` and `Jwt__Key` (32+ random characters) using user secrets or environment variables.
3. Set `SeedAdmin__Email` and `SeedAdmin__Password` only for the initial administrator. Development startup applies migrations and seeds roles/admin when configured; sample events are seeded in Development when the administrator is available.
4. From the repository root, run `dotnet ef migrations add InitialCreate --project backend/EventManagement.Infrastructure --startup-project backend/EventManagement.API`, then `dotnet run --project backend/EventManagement.API`.
5. In `frontend/EventManagement.Web`, run `npm install`, set `VITE_API_URL` to the API `/api` base URL, then run `npm run dev`.

For a production API, set `Database__ApplyMigrationsOnStartup=true` only when using a controlled deployment slot and a migration-reviewed release. Configure CORS via `Web__Origins__0`, JWT signing key via Azure Key Vault, and auth request limits via `RateLimiting:AuthPermitLimit` and `RateLimiting:AuthWindowMinutes`.
