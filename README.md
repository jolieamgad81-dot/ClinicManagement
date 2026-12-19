# Clinic Management API

ASP.NET Core 9 Web API for clinics. Layers: Controller -> Service (DTOs + AutoMapper) -> Generic Repository -> EF Core (SQL Server).

## Run
1. Check `ConnectionStrings:DefaultConnection` in `appsettings.json` (default: `.\SQLEXPRESS`).
2. `dotnet run` (or F5). The `InitialCreate` migration and `Files/clinics.json` seed data are applied on startup.
3. Swagger opens at `/swagger`. Ready-made requests are in `ClinicManagement.http`.

## Endpoints
| Method | Route | Body | Success | Failure |
|---|---|---|---|---|
| GET | api/clinics | | 200 + list | |
| GET | api/clinics/{id} | | 200 + clinic | 404 |
| POST | api/clinics | CreateClinicDto | 201 + Location + clinic | 400 (automatic) |
| PUT | api/clinics/{id} | UpdateClinicDto | 204 | 400, 404 |
| PATCH | api/clinics/{id}/status | ClinicStatusDto | 204 | 404 |
| DELETE | api/clinics/{id} | | 204 | 404 |

New clinics start active (`IsActive = true`). Clinic names are unique (unique index).
