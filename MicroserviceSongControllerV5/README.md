# MicroserviceSongControllerV5

REST microservice for full CRUD over the SQL Server table `TBL_SONG` (PoliMusic),
built with **.NET 10 (LTS)**, **ASP.NET Core MVC controllers** (attribute routing),
**Entity Framework Core 10** (database-first, Fluent API mapping), and **Swagger UI**
(Swashbuckle 10). This is the controller-based counterpart of `MicroserviceSongV5`
(Minimal APIs) and follows the same layering, DTO and error-handling conventions.

## Project structure

```
MicroserviceSongControllerV5/
├── Controllers/
│   └── SongsController.cs            # /api/songs CRUD endpoints (thin HTTP layer)
├── Data/
│   └── SongDbContext.cs              # DbContext + explicit Fluent API mapping
├── DTOs/
│   ├── SongCreateDto.cs              # POST payload + Data Annotations
│   ├── SongReadDto.cs                # Response model (entity never exposed)
│   └── SongUpdateDto.cs              # PUT payload + Data Annotations
├── Models/
│   └── Song.cs                       # Entity mapped to TBL_SONG
├── Services/
│   ├── Interfaces/
│   │   └── ISongService.cs           # Application-service contract
│   └── SongService.cs                # EF Core implementation (scoped)
├── Properties/
│   └── launchSettings.json           # http://localhost:5050 (http profile)
├── MicroserviceSongControllerV5.csproj
├── MicroserviceSongControllerV5.http # Ready-to-run HTTP requests
├── Program.cs                        # DI, EF Core, ProblemDetails, Swagger
└── appsettings.json                  # ConnectionStrings:DefaultConnection
```

## Requirements

- .NET SDK 10.0.x (verified with 10.0.401)
- SQL Server reachable at `localhost`
- Database `BDD_PoliMusic_Song` with table `TBL_SONG`

## NuGet packages

```powershell
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.16
dotnet add package Swashbuckle.AspNetCore --version 10.3.1
```

`Microsoft.EntityFrameworkCore.Design` is design-time only (`PrivateAssets="all"`).

## Configuration and security

`appsettings.json` holds the local development connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=BDD_PoliMusic_Song;User Id=usr_polimusic;Password=Politecnica1;Encrypt=False;"
}
```

`Program.cs` reads it through `builder.Configuration.GetConnectionString("DefaultConnection")`.

> **Never keep real credentials in `appsettings.json` outside local development.**
> Use User Secrets (`dotnet user-secrets set "ConnectionStrings:DefaultConnection" "..."`),
> the `ConnectionStrings__DefaultConnection` environment variable, or a secret
> manager (Azure Key Vault, AWS Secrets Manager) in shared/deployed environments.

## Database

```sql
CREATE TABLE [TBL_SONG](
    [ID_SONG]   INT IDENTITY(1,1) NOT NULL,
    [SONG_NAME] VARCHAR(50)       NOT NULL,
    [SONG_PATH] VARCHAR(255)      NOT NULL,
    [PLAYS]     INT               NULL,
    CONSTRAINT [PK_TBL_SONG] PRIMARY KEY CLUSTERED ([ID_SONG] ASC)
);
```

The Fluent API in `Data/SongDbContext.cs` maps exactly this schema:
`varchar(50)` / `varchar(255)` via `IsUnicode(false)` + `HasMaxLength`, `PLAYS` nullable,
and `ID_SONG` as `ValueGeneratedOnAdd()`.

### Status on this machine

`BDD_PoliMusic_Song` does not exist yet on this workstation; the legacy database
`BDD_PoliMusic` exists with the identical `TBL_SONG` schema. The API was verified
end-to-end against `BDD_PoliMusic` using a temporary `ConnectionStrings__DefaultConnection`
override (all CRUD verbs, 200/201/204/400/404, ProblemDetails, Swagger JSON/UI).
Test rows were deleted afterwards.

To create the target database (run once as a sysadmin/dbcreator):

```sql
CREATE DATABASE [BDD_PoliMusic_Song];
GO
USE [BDD_PoliMusic_Song];
CREATE USER [usr_polimusic] FOR LOGIN [usr_polimusic];
ALTER ROLE [db_owner] ADD MEMBER [usr_polimusic];
GO
-- then create TBL_SONG with the DDL above
```

## Running

```powershell
dotnet run --project MicroserviceSongControllerV5 --launch-profile http
```

- Swagger UI: <http://localhost:5050/swagger>
- OpenAPI JSON: <http://localhost:5050/swagger/v1/swagger.json>
- `GET /` redirects to `/swagger`.

## Endpoints

| Method   | Route                 | Success                           | Errors      |
|----------|-----------------------|-----------------------------------|-------------|
| `GET`    | `/api/songs`          | `200 OK` – `SongReadDto[]`        | `500`       |
| `GET`    | `/api/songs/{id:int}` | `200 OK` – `SongReadDto`          | `404`, `500`|
| `POST`   | `/api/songs`          | `201 Created` + `Location` + body | `400`, `500`|
| `PUT`    | `/api/songs/{id:int}` | `204 No Content`                  | `400`, `404`, `500` |
| `DELETE` | `/api/songs/{id:int}` | `204 No Content`                  | `404`, `500`|

Request body for POST/PUT (`ID_SONG` is never accepted from clients):

```json
{
  "songName": "Bohemian Rhapsody",
  "songPath": "/music/queen/bohemian-rhapsody.mp3",
  "plays": 0
}
```

Validation rules: `songName` required, max 50; `songPath` required, max 255;
`plays` optional, `>= 0`. Values are trimmed before saving.

Errors use RFC 9457 `ProblemDetails` / `ValidationProblemDetails`.
