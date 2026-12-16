# AppWebAvJotcelynGodoy

PoliMusic repository: legacy .NET Framework versions (V2–V4) plus the new .NET 10 microservice.

## Projects

- **MicroserviceSongV5** – ASP.NET Core Minimal APIs + EF Core 10 + Swagger UI, full CRUD for `TBL_SONG` in SQL Server.
  See [MicroserviceSongV5/README.md](MicroserviceSongV5/README.md) for architecture, setup, migrations and API documentation.

```powershell
dotnet run --project MicroserviceSongV5 --launch-profile http
# Swagger UI: http://localhost:5026/swagger
```
