# API Documentation Service

A **standalone documentation service** that hosts **Scalar API Reference** and keeps docs in sync with your APIs. Configuration is stored in **SQL Server** and can be refreshed without restarting the app.

---

## How it works

1. **ApiDocumentation** is a separate ASP.NET Core app that:
   - Hosts the Scalar UI at a route defined in the database (default **`/api-docs`**)
   - Fetches OpenAPI (Swagger) JSON from API URLs configured in the database
   - Caches the specs and serves them to Scalar

2. **Configuration** comes from two SQL Server tables:
   - **AppConfiguration** (one row): global settings and Scalar UI (title, theme, layout, specs directory, refresh-on-request, etc.)
   - **ProjectConfiguration** (one row per API): Name, Title, OpenApiUrl, Description, SwaggerUiUrl, DisplayOrder  
   Config is cached in memory with a short TTL (e.g. 60 seconds); changes in the DB are picked up automatically.

3. **When docs get updated**
   - **On startup:** a hosted service fetches OpenAPI from all configured API URLs and saves them under the configured specs directory.
   - **When you open the docs:** middleware can refresh the cached specs on each request to the Scalar route (if `RefreshOnScalarRequest` is enabled in the DB).

4. **Your APIs** only need to expose Swagger (e.g. `/swagger/v1/swagger.json`). No Scalar or doc code is added to them.

---

## Quick start

1. **Create the database** (one-time):
   - **Option A – PowerShell (recommended):**  
     From the repo root, run:
     ```powershell
     .\Setup-Database.ps1
     ```
     For a named instance: `.\Setup-Database.ps1 -Server ".\SQLEXPRESS"`  
     For SQL auth: `.\Setup-Database.ps1 -UseSqlAuth -User "sa" -Password "YourPassword"`
   - **Option B – Manual:**  
     Run `Scripts\Create-ApiDocumentationDb.sql` in SQL Server Management Studio or with `sqlcmd -S . -E -i Scripts\Create-ApiDocumentationDb.sql`.

2. **Set the connection string** in `ApiDocumentation/appsettings.json` (or `appsettings.Development.json`):
   ```json
   "ConnectionStrings": {
     "ApiDocumentationDb": "Server=.;Database=ApiDocumentationDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
   For SQL authentication: `Server=.;Database=ApiDocumentationDb;User Id=...;Password=...;TrustServerCertificate=True;`

3. **Run your APIs** so their Swagger endpoints are reachable at the URLs stored in `ProjectConfiguration`.

4. **Run the documentation service**
   ```bash
   cd ApiDocumentation
   dotnet run
   ```
   Then open the docs URL (default **http://localhost:5050/api-docs** — the path comes from the `ScalarRoute` column in `AppConfiguration`).

5. **Change configuration** by updating the `AppConfiguration` and `ProjectConfiguration` tables in SQL Server. Changes apply within the cache TTL (about 60 seconds) without restarting the app.

---

## Project layout

```
APIDocumentation/
├── ApiDocumentation/              # Standalone doc service
│   ├── Program.cs                 # Scalar + endpoints + middleware; bootstrap from DB
│   ├── appsettings.json           # ConnectionStrings (and logging); no API list here
│   ├── Configuration/           # Options, Scalar UI, extensions
│   ├── Data/                      # EF entities + DbContext for AppConfiguration, ProjectConfiguration
│   ├── Services/                  # Config loader (DB + cache), OpenAPI refresh
│   ├── Middleware/                # RefreshDocsMiddleware – refreshes on docs route request
│   └── HostedServices/            # StartupRefreshHostedService – refreshes on app start
├── Scripts/
│   └── Create-ApiDocumentationDb.sql   # DB schema + seed (run once or via Setup-Database.ps1)
├── Setup-Database.ps1             # Runs Create-ApiDocumentationDb.sql (sqlcmd or Invoke-Sqlcmd)
└── README.md
```

---

## Configuration (database)

Runtime configuration is **entirely from the database**; the only app setting required is the connection string.

| appsettings.json | Purpose |
|------------------|--------|
| **ConnectionStrings:ApiDocumentationDb** | SQL Server connection to the database that contains `AppConfiguration` and `ProjectConfiguration`. |

**AppConfiguration** (single row, e.g. `Id = 1`): `SpecsDirectory`, `RefreshOnScalarRequest`, `ScalarRoute`, `PageTitle`, `FaviconPath`, `Theme`, `Layout`, `ForceDarkMode`, `HideSearch`, `ShowOperationId`, `HideDeveloperTools`, `ExpandAllTags`, `SortTagsAlphabetically`, `SortOperationsByMethod`, `ProxyUrl`, `MetaTitle`, `MetaDescription`, `IntroHtml`, `HeaderLogoPath`, `CustomToolbarHtml`.

**ProjectConfiguration** (one row per API): `Name`, `Title`, `OpenApiUrl`, `Description`, `SwaggerUiUrl`, `DisplayOrder`, `IsActive`. Only rows with `IsActive = 1` are shown in the docs.

Edit these tables (e.g. in SSMS) to add/remove APIs or change the docs page behavior. No app restart needed; the config loader uses a short cache TTL.

---

## Documenting endpoints

Brief descriptions for each endpoint are shown in Scalar when the **source APIs** expose them in their OpenAPI spec. This service does not define endpoint text; it only displays what it fetches.

**You should update the endpoints** in each API project (LIS_RP, SMS, NPF, etc.) by adding a **summary** (and optionally **description**) for every operation. Scalar will then show them automatically—no changes needed in this documentation service.

**In your API projects** (e.g. ASP.NET Core with Swashbuckle), add operation metadata on each action:

```csharp
[HttpGet]
[SwaggerOperation(Summary = "List all permit applications",
                 Description = "Returns paginated permits. Use query params for filter and sort.")]
public async Task<ActionResult<List<PermitDto>>> GetPermits([FromQuery] PermitFilter filter)
```

- **Summary** — Short one-line label (e.g. "List all permit applications"). Shown in the endpoint list.
- **Description** — Optional longer text for the operation details in Scalar.

After you update and redeploy an API, refresh the docs page (or rely on `RefreshOnScalarRequest`) so this service pulls the new spec. The updated summaries and descriptions will appear in Scalar.

---

## When docs are updated

| When | What happens |
|------|-------------------------------|
| You **run** the documentation service | Hosted service runs at startup and fetches all `ProjectConfiguration` OpenAPI URLs into the configured specs directory. |
| You **open** the docs route (e.g. `/api-docs`) | If `RefreshOnScalarRequest` is true in `AppConfiguration`, middleware fetches latest OpenAPI from each API and updates the cache; Scalar then loads the updated specs. |
| You **change API code** | Rebuild and run the API; then run the doc service again or refresh the docs page so the middleware pulls the new spec. |
| You **change config in the DB** | Within the cache TTL (e.g. 60 seconds), the next request will see the new config. No restart needed. |

---

## Scripts

| Script | Description |
|--------|-------------|
| **Scripts/Create-ApiDocumentationDb.sql** | Creates `ApiDocumentationDb`, tables `AppConfiguration` and `ProjectConfiguration`, and seed data. Safe to run multiple times (uses `IF NOT EXISTS` / empty checks). |

---

## .NET Framework APIs

Your API projects can be .NET Framework (e.g. Web API 2 with Swashbuckle) as long as they expose a Swagger JSON URL. Add a row to `ProjectConfiguration` with that `OpenApiUrl`; the documentation service will fetch and display it like any other source.
