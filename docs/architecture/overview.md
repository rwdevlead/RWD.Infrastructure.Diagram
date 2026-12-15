# Architecture Overview

**RWD.Infrastructure.Diagram (InfraDraw)** uses a monolithic, Clean Architecture / DDD-lite design packaged into a single deployable container.

---

## Solution Structure

| Layer | Project / Path | Responsibility |
| :--- | :--- | :--- |
| **Core** | `src/Backend/RWD.Infrastructure.Diagram.Core` | Domain entities (`BaseEntity` subclasses) and repository/unit-of-work interfaces (`IRepository<T>`, `IUnitOfWork`). |
| **Infrastructure** | `src/Backend/RWD.Infrastructure.Diagram.Infrastructure` | EF Core `AppDbContext`, SQLite migrations, `Repository<T>`, `UnitOfWork`, `SqliteConnectionHelper`, and `SqlitePragmaInterceptor`. |
| **API** | `src/Backend/RWD.Infrastructure.Diagram.Api` | .NET 10 Minimal API endpoints, DTOs, Swagger/OpenAPI, health checks, and static SPA hosting. |
| **Frontend** | `src/Frontend` | React + Vite + TypeScript SPA with Zustand state management and Cytoscape.js topology visualization. |
| **Tests** | `test/Backend/RWD.Infrastructure.Diagram.Tests`, `src/Frontend/src/test` | xUnit backend unit tests and Vitest/React Testing Library frontend tests. |

---

## Single-Container Packaging

In production (see [Dockerfile](../../Dockerfile)), the Vite build output (`src/Frontend/dist`) is copied into the ASP.NET Core `wwwroot/` directory:
- Static assets and `index.html` are served by `UseDefaultFiles()` and `UseStaticFiles()`.
- API routes live under `/api/*` and `/health`.
- Unmatched client-side routes fall back to `index.html` via `MapFallbackToFile("index.html")` so React Router handles browser navigation.

---

## Further Reading
- [API Architecture](api.md)
- [Database Architecture](database.md)
- [Frontend Architecture](frontend.md)
