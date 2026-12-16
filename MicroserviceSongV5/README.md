# MicroserviceSongV5

REST microservice for full CRUD over the SQL Server table `TBL_SONG` (PoliMusic),
built with **.NET 10 (LTS)**, **ASP.NET Core Minimal APIs** (`MapGroup`),
**Entity Framework Core 10**, and **Swagger UI** (Swashbuckle 10).

## Project structure

```
MicroserviceSongV5/
├── Data/
│   ├── SongDbContext.cs              # DbContext + Fluent API mapping
│   └── Migrations/                   # EF Core InitialCreate migration + snapshot
├── DTOs/
│   ├── SongRequest.cs                # POST/PUT payload (no ID_SONG) + validation
│   └── SongResponse.cs               # Read model returned by the API
├── Endpoints/
│   └── SongEndpoints.cs              # MapGroup("/api/songs") + 5 CRUD handlers
├── Models/
│   └── Entities/
│       └── Song.cs                   # Entity mapped to TBL_SONG
├── Properties/
│   └── launchSettings.json           # http://localhost:5026 (http profile)
├── Validation/
│   └── DataAnnotationsValidator.cs   # DataAnnotations -> ValidationProblem errors
├── MicroserviceSongV5.csproj
├── MicroserviceSongV5.http           # Ready-to-run HTTP requests (VS / Rider)
├── Program.cs                        # DI, EF Core, ProblemDetails, Swagger, endpoints
├── appsettings.json                  # ConnectionStrings:DefaultConnection
└── appsettings.Development.json      # SQL logging for local development
```

## Requirements

- .NET SDK 10.0.x (project verified with SDK 10.0.401)
- SQL Server accessible at `localhost` (Express/Developer/Standard)
- `dotnet-ef` 10.0.16 (only needed for migrations/database updates)

## Configuration

`appsettings.json` contains the local development connection string, as requested:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BDD_PoliMusic_Song;User Id=usr_polimusic;Password=Politecnica1;Encrypt=False;"
  }
}
```

`Program.cs` reads it with `builder.Configuration.GetConnectionString("DefaultConnection")`
and registers the context:

```csharp
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(3)));
```

### Credentials outside local development

Do **not** keep real credentials in `appsettings.json` in shared or deployed
environments. ASP.NET Core loads configuration in this order (later wins):
`appsettings.json` -> `appsettings.{Environment}.json` -> User Secrets
(Development only) -> environment variables -> command-line arguments.

```powershell
# User Secrets (local development only; UserSecretsId is already in the .csproj)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" `
  "Server=myserver;Database=BDD_PoliMusic_Song;User Id=app_user;Password=***;Encrypt=True;TrustServerCertificate=False;" `
  --project MicroserviceSongV5

# Environment variable (any environment; double underscore = configuration separator)
$env:ConnectionStrings__DefaultConnection = "Server=myserver;Database=BDD_PoliMusic_Song;User Id=app_user;Password=***;Encrypt=True;"
# bash: export ConnectionStrings__DefaultConnection="Server=myserver;..."
```

For production prefer a secret store (Azure Key Vault, AWS Secrets Manager,
Docker/Kubernetes secrets), a least-privilege SQL login, `Encrypt=True`, and
TLS termination. `Encrypt=False` is only for this local SQL Server setup.

## Database status and setup

Schema expected by the service (identical to the legacy PoliMusic table):

```sql
CREATE TABLE [TBL_SONG](
    [ID_SONG]   INT IDENTITY(1,1) NOT NULL,
    [SONG_NAME] VARCHAR(50)       NOT NULL,
    [SONG_PATH] VARCHAR(255)      NOT NULL,
    [PLAYS]     INT               NULL,
    CONSTRAINT [PK_TBL_SONG] PRIMARY KEY CLUSTERED ([ID_SONG] ASC)
);
```

The Fluent API mapping in `Data/SongDbContext.cs` produces exactly this schema;
the included `Data/Migrations/*_InitialCreate.cs` creates `TBL_SONG` with
`ID_SONG int IDENTITY`, `SONG_NAME varchar(50)`, `SONG_PATH varchar(255)`,
`PLAYS int NULL`, and `PK_TBL_SONG`.

### Does `BDD_PoliMusic_Song` already exist?

Checked on this machine with `sqlcmd`:

- `BDD_PoliMusic_Song` **does not exist yet**.
- The legacy database `BDD_PoliMusic` **does exist** (17 songs, same `TBL_SONG` schema).
- The configured login `usr_polimusic` is `db_owner` of `BDD_PoliMusic` but has
  **no `CREATE DATABASE` permission** on the server. Therefore
  `dotnet ef database update` cannot create the new database until a sysadmin
  or `dbcreator` creates it and grants access, for example:

```sql
-- Run once as sysadmin / dbcreator
CREATE DATABASE [BDD_PoliMusic_Song];
GO
USE [BDD_PoliMusic_Song];
CREATE USER [usr_polimusic] FOR LOGIN [usr_polimusic];
ALTER ROLE [db_owner] ADD MEMBER [usr_polimusic];
GO
```

Also verify existence at any time with:

```powershell
sqlcmd -S localhost -U usr_polimusic -P Politecnica1 -d master `
  -Q "SELECT DB_ID('BDD_PoliMusic_Song') AS DatabaseId;"
```

A `NULL` result means the database does not exist.

### Migration commands

Run from the repository root (`AppWebAvJotcelynGodoy/`):

```powershell
# Install the EF Core CLI tool once (already installed in this environment)
dotnet tool install --global dotnet-ef --version 10.0.16

# Create the database and TBL_SONG from the included InitialCreate migration.
# Run ONLY when the target database/table does not exist yet.
dotnet ef database update --project MicroserviceSongV5 --startup-project MicroserviceSongV5

# Reference: create a new migration after changing the entity/configuration
dotnet ef migrations add <MigrationName> --project MicroserviceSongV5 --startup-project MicroserviceSongV5 --output-dir Data/Migrations

# Reference: preview the SQL that migrations will execute (no DB connection needed)
dotnet ef migrations script --project MicroserviceSongV5 --startup-project MicroserviceSongV5 --idempotent
```

If you are inside `MicroserviceSongV5/`, the same commands are simply
`dotnet ef database update`, `dotnet ef migrations add ...`, etc.

**If `TBL_SONG` already exists** (for example in `BDD_PoliMusic`), do **not** run
`dotnet ef database update`: the migration would try to `CREATE TABLE TBL_SONG`
again and fail. The service maps to the existing table as-is; either skip
migrations or baseline `__EFMigrationsHistory` manually.

### Runtime verification performed

Because `BDD_PoliMusic_Song` does not exist and `usr_polimusic` cannot create it,
the API was exercised end-to-end against the existing `BDD_PoliMusic` database
(identical schema) using a temporary `ConnectionStrings__DefaultConnection`
override. All 77 checks passed: CRUD, 200/201/204/400/404, ProblemDetails,
validation, Swagger JSON/UI, and XML docs. The test rows were deleted afterwards
(17 original rows remain, 0 `ZZ_TEST_%` rows); the `IDENTITY` counter of
`BDD_PoliMusic.dbo.TBL_SONG` advanced due to those inserts.

## CLI commands (from scratch)

From the repository root:

```powershell
# 1) Scaffold the empty ASP.NET Core project (files then added/replaced as in this repo)
dotnet new web -n MicroserviceSongV5 -f net10.0

# 2) Add NuGet packages (already referenced in MicroserviceSongV5.csproj)
dotnet add MicroserviceSongV5 package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16
dotnet add MicroserviceSongV5 package Microsoft.EntityFrameworkCore.Design --version 10.0.16
dotnet add MicroserviceSongV5 package Swashbuckle.AspNetCore --version 10.3.1

# 3) Enable User Secrets for local development (UserSecretsId already in .csproj)
dotnet user-secrets init --project MicroserviceSongV5

# 4) EF Core CLI tool
dotnet tool install --global dotnet-ef --version 10.0.16

# 5) Add the project to the solution (already done)
dotnet sln SlnAppPoliMusic.slnx add MicroserviceSongV5/MicroserviceSongV5.csproj --solution-folder "MicroserviceSongV5_NET10_MinimalApi"

# 6) Restore and build
dotnet restore MicroserviceSongV5
dotnet build MicroserviceSongV5

# 7) Migrations (already generated in Data/Migrations; regenerate only if needed)
dotnet ef migrations add InitialCreate --project MicroserviceSongV5 --startup-project MicroserviceSongV5 --output-dir Data/Migrations

# 8) Create/update the database (requires the database to exist with permissions; see above)
dotnet ef database update --project MicroserviceSongV5 --startup-project MicroserviceSongV5

# 9) Run the API
dotnet run --project MicroserviceSongV5 --launch-profile http
```

> `Microsoft.EntityFrameworkCore.Design` is marked `PrivateAssets="all"` so the
> design-time package is not published with the application.

## Running and Swagger UI

```powershell
dotnet run --project MicroserviceSongV5 --launch-profile http
```

- Swagger UI: <http://localhost:5026/swagger>
- OpenAPI JSON: <http://localhost:5026/swagger/v1/swagger.json>
- `GET /` redirects to `/swagger`.

Swagger UI shows all five operations, request/response DTO schemas with
constraints and examples, XML summaries/descriptions, and every documented
status code. Use **Try it out** to call the API interactively. Swagger is
enabled in all environments here for the assignment; restrict or disable it in
production.

## Endpoints

Base route: `/api/songs` (grouped with `MapGroup` and tagged `Songs`).

| Method   | Route                  | Success                          | Errors               |
|----------|------------------------|----------------------------------|----------------------|
| `GET`    | `/api/songs`           | `200 OK` – `SongResponse[]`      | `500`                |
| `GET`    | `/api/songs/{id:int}`  | `200 OK` – `SongResponse`        | `404`, `500`         |
| `POST`   | `/api/songs`           | `201 Created` + `Location` + body| `400`, `500`         |
| `PUT`    | `/api/songs/{id:int}`  | `204 No Content`                 | `400`, `404`, `500`  |
| `DELETE` | `/api/songs/{id:int}`  | `204 No Content`                 | `404`, `500`         |

JSON uses camelCase:

```json
{
  "idSong": 1,
  "songName": "Bohemian Rhapsody",
  "songPath": "/music/queen/bohemian-rhapsody.mp3",
  "plays": 12
}
```

### Request payload (`SongRequest`) for POST and PUT

```json
{
  "songName": "Bohemian Rhapsody",
  "songPath": "/music/queen/bohemian-rhapsody.mp3",
  "plays": 0
}
```

- `ID_SONG` is **not** part of the DTO. If a client sends `idSong`, it is ignored
  (POST uses the SQL Server identity value; PUT uses the route `{id}`).
- `songName`: required, cannot be blank, max 50 characters.
- `songPath`: required, cannot be blank, max 255 characters.
- `plays`: optional/nullable; when supplied must be `>= 0`.
- Names/paths are trimmed before saving.
- PUT is a full replacement: omitting `plays` or sending `null` clears it.

### Error format (ProblemDetails / ValidationProblemDetails)

All errors use `application/problem+json` via `AddProblemDetails()`,
`TypedResults.Problem`, `TypedResults.ValidationProblem`, `UseExceptionHandler`,
and `UseStatusCodePages`.

`400 Bad Request` example (POST/PUT validation):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "songName": ["SONG_NAME is required and cannot be blank."],
    "songPath": ["SONG_PATH is required and cannot be blank."],
    "plays": ["PLAYS cannot be negative."]
  },
  "traceId": "00-..."
}
```

`404 Not Found` example (GET/PUT/DELETE):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Song not found",
  "status": 404,
  "detail": "No song with ID_SONG = 999 exists.",
  "instance": "/api/songs/999",
  "traceId": "00-..."
}
```

### Quick test with curl

```powershell
# List
curl.exe http://localhost:5026/api/songs

# Create
curl.exe -i -X POST http://localhost:5026/api/songs `
  -H "Content-Type: application/json" `
  -d '{\"songName\":\"Bohemian Rhapsody\",\"songPath\":\"/music/queen/bohemian-rhapsody.mp3\",\"plays\":0}'

# Get by id
curl.exe http://localhost:5026/api/songs/1

# Update
curl.exe -i -X PUT http://localhost:5026/api/songs/1 `
  -H "Content-Type: application/json" `
  -d '{\"songName\":\"Bohemian Rhapsody (Remastered)\",\"songPath\":\"/music/queen/bohemian-rhapsody-rm.mp3\",\"plays\":12}'

# Delete
curl.exe -i -X DELETE http://localhost:5026/api/songs/1
```

See `MicroserviceSongV5.http` for equivalent requests usable directly from
Visual Studio / JetBrains Rider.
