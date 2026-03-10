# ApiDocumentationApp

.NET 8 MVC app with login and database schema viewer, using **ApiDocumentationDb**.

## Run

```bash
cd ApiDocumentationApp
dotnet run
```

Open https://localhost:5xxx (or http) and you will be redirected to **Log in** if not authenticated.

## Database

- **Connection string** is in `appsettings.json` under `ConnectionStrings:ApiDocumentationDb`.
- **Schema** is scaffolded in `Data/Entities` and `Data/ApiDocumentationDbContext.cs`. Tables: `AppConfiguration`, `ProjectConfiguration`, `Users`, `UserProjectRights`.

## Login

- Login validates against the **Users** table (UserName, PasswordHash, IsActive).
- Passwords are verified with **BCrypt**. Stored hashes in the database must be BCrypt (e.g. from `BCrypt.Net.BCrypt.HashPassword(plainPassword)`). If your DB uses another algorithm, change `Services/AuthService.cs`.

To create a BCrypt hash for a test user (e.g. in a small console app or script):

```csharp
var hash = BCrypt.Net.BCrypt.HashPassword("YourPassword");
// Insert into Users (UserName, PasswordHash, Role, IsActive, CreatedAtUtc) values ('admin', @hash, 'Admin', 1, GETUTCDATE())
```

## Schema viewer

After logging in, open **Schema** in the nav to see the database schema (tables and columns) from the current EF Core model.

## Project layout

- `Controllers/AccountController.cs` — Login / Logout
- `Controllers/SchemaController.cs` — Schema viewer (requires login)
- `Data/` — DbContext and entities (scaffolded from ApiDocumentationDb)
- `Services/AuthService.cs` — User validation (BCrypt)
- `Views/Account/Login.cshtml` — Login page
