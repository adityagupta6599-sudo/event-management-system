# Azure deployment

1. Create an Azure SQL database and an Azure App Service for the API and another for the static SPA.
2. Configure API App Service settings: `ConnectionStrings__DefaultConnection`, `Jwt__Issuer`, `Jwt__Audience`, `Jwt__Key`, `SeedAdmin__Email`, `SeedAdmin__Password`, `ApplicationInsights__ConnectionString`, `Web__Origins__0`, and `Database__ApplyMigrationsOnStartup` as appropriate. Store secrets in Key Vault references.
3. Create GitHub environment `production`, set `AZURE_API_APP_NAME`, `AZURE_WEB_APP_NAME`, and `VITE_API_URL` variables; add publish profile secrets `AZURE_API_PUBLISH_PROFILE` and `AZURE_WEB_PUBLISH_PROFILE`.
4. Protect `main` with required CI checks and review. The deployment workflows publish API and SPA artifacts on changes to their respective paths.
5. Prefer a staging slot and reviewed EF migrations for schema changes. Enable HTTPS-only, managed identity where practical, Application Insights, and SQL firewall restrictions.

The API health probe is `/health`. Azure SQL free-tier availability and limits vary by subscription and region; check the current Azure offer before selecting the database SKU.
