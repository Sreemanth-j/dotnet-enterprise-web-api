# Architecture

The sample starts as a small ASP.NET Core API and is intended to evolve toward Clean Architecture.

## Current implementation
- HTTP endpoints are hosted in `src/Enterprise.Api`.
- The sample uses an in-memory concurrent dictionary so the API can be explored without external infrastructure.
- The in-memory store is intentionally a teaching scaffold, not durable production persistence.

## Target evolution
1. Move domain records and rules into a Domain project.
2. Add Application use cases and validation.
3. Add Infrastructure persistence with EF Core and SQL Server.
4. Add authentication/authorization and integration tests.
5. Add observability and deployment configuration.

## Local run
```bash
dotnet run --project src/Enterprise.Api/Enterprise.Api.csproj
```

The API exposes `GET /health`, `GET /api/work-items`, `GET /api/work-items/{id}`, `POST /api/work-items`, and `PATCH /api/work-items/{id}/complete`.
