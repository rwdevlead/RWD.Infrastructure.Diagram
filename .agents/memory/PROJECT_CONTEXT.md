# PROJECT_CONTEXT.md — Long-Term Project Context

## 1. Project Overview
- **Project Name:** RWD.Infrastructure.Diagram (InfraDraw)
- **Purpose:** A lightweight, self-hosted infrastructure documentation and visualization tool.
- **Primary Goals:**
  - React frontend (Vite).
  - .NET 10 Minimal API backend.
  - SQLite persistence.
  - Docker-first, single-container deployment.
  - Maintainable Clean Architecture with minimal operational overhead.

## 2. Technical Stack & Dependencies
- **Core Languages & Frameworks:** C# (.NET 10 Minimal API), TypeScript, React (Vite), Zustand, Vanilla CSS.
- **Database & Storage:** SQLite via Entity Framework Core (`/data/homelab-hub.db` in production/containers, `data/homelab-hub.db` in Development, configurable via `DATABASE_URL`). Share-safe defaults (`SqliteConnectionHelper`, `SqlitePragmaInterceptor`): `Pooling=false`, `DefaultTimeout=30`, `PRAGMA journal_mode=DELETE`, `PRAGMA busy_timeout=10000`, and `PRAGMA foreign_keys=ON` (overridable via `DATABASE_POOLING`, `DATABASE_JOURNAL_MODE`, `DATABASE_BUSY_TIMEOUT_MS`).
- **Key Libraries / Infrastructure:**
  - Cytoscape.js & `react-cytoscapejs` (network diagram visualization).
  - Swashbuckle / OpenAPI 6.6.2 (Swagger documentation).
  - Docker & Docker Compose (multi-stage build serving React SPA statically from ASP.NET).
  - Root `Makefile` for developer workflow orchestration.

## 3. Architecture & Core Patterns
- **Architecture Pattern:** Clean Architecture / DDD-lite with Repository Pattern and REST APIs.
- **Directory Layout:**
  - `src/Backend/RWD.Infrastructure.Diagram.Core`: Domain models (`Entities/BaseEntity`, Hardware, VirtualMachine, App, Storage, Network, NetworkMember, NetworkShare, Relationship, MapLayout, Document) and interface abstractions (`IRepository`, `IUnitOfWork`).
  - `src/Backend/RWD.Infrastructure.Diagram.Infrastructure`: Data access implementations, `AppDbContext`, and EF Core migrations.
  - `src/Backend/RWD.Infrastructure.Diagram.Api`: Minimal API endpoints, Swagger UI setup, static SPA file hosting, and application entry point (`Program.cs`).
  - `src/Frontend`: React Vite client SPA (components, pages, routing, Zustand store, Cytoscape diagram).
  - `test/`: Test suites directory.
- **Canonical Design Decisions:**
  - *ADR-001 (2026-06-22):* Ported backend from Flask/Python to .NET 10 Minimal API + EF Core for performance and static type safety.
  - *ADR-002 (2026-06-22):* Ported frontend from Svelte to React (Vite) + Vanilla CSS to leverage Cytoscape.js graph ecosystem.
  - Unified single-container deployment: React frontend is built and served via ASP.NET static file middleware (`UseDefaultFiles`, `UseStaticFiles`, `MapFallbackToFile`).
  - API response envelope: Standardized JSON wrappers `{"data": ...}` or `{"error": ...}`.

## 4. Domain & Data Concepts
- **Core Domain Entities:**
  - `Hardware`: Physical servers/hosts (specs, IPs, locations).
  - `VirtualMachine`: Virtualized instances mapped to physical hardware hosts.
  - `App`: Services/applications mapped to hardware or VMs with ports/URLs.
  - `Storage`: Storage pools associated with hardware or VMs.
  - `NetworkShare`: SMB/NFS shared folders hosted on storage pools.
  - `Network`: Subnets, VLANs, gateways, and color definitions.
  - `NetworkMember`: Junction associating entities with networks and IPs.
  - `Relationship`: Directed dependencies between entities.
  - `MapLayout`: Saved X/Y coordinate positions for diagram visualization.
  - `Document`: Hierarchical markdown documentation wiki nodes.
- **Business Rules:**
  - Entities inherit from `BaseEntity` (Id, CreatedAt, UpdatedAt).
  - XML summary comments (`/// <summary>`) required on public members.
  - Layout positions auto-persist via `/api/map/layout`.

## 5. Constraints & Non-Goals
- **Hard Constraints:**
  - Zero external cloud services: must be fully self-contained and run on a single local server or homelab instance.
  - Lean memory footprint: avoid heavyweight ORMs or framework abstractions beyond EF Core SQLite.
- **Explicit Non-Goals:**
  - Microservices or CQRS architectures (prohibited unless explicitly justified).
  - Complex cloud-native orchestration (Kubernetes operators, distributed caches).

## 6. Architecture & Milestone Log
- `2026-06-22`: Ported solution to .NET 10, configured Clean Architecture and EF Core SQLite persistence.
- `2026-06-29`: Scaffolded React Vite frontend, implemented core inventory CRUD pages, Network Shares, and interactive Cytoscape network map.
- `2026-07-06`: Unified container packaging (single container image serving both API and SPA static files), implemented global inventory search, and built user help/guide page.
- `2026-07-07`: Rebranded user interface to "InfraDraw".
- `2026-09-21`: Migrated AI workflow to RWD.Ai.Stack standards (`.agents/standards/`, `.agents/memory/`, `.agents/skills/`).
- `2026-09-21`: Established comprehensive Test & Quality Suite with .NET 10 xUnit backend tests and Vitest/RTL frontend tests wired to `Makefile`.
- `2026-12-13`: Migrated AI workflow from copied `.agents/` framework files to the global `rwd-ai-stack` Antigravity plugin, keeping only project-owned `AGENTS.md`, `.agents/memory/*`, `.agents/settings.json`, and `.github/pull_request_template.md`.
- `2026-12-13`: Completed Work Stream 2 (CI/CD & Publishing): configured Frontend ESLint and fixed lint/type issues, formatted Backend C# code, and added GitHub Actions workflows for CI (`ci.yml`), `release-please` versioning (`release.yml`), and multi-arch GHCR publishing (`publish.yml`).
- `2026-12-13`: Fixed `sqlite:///` path resolution and added share-safe SQLite defaults (`SqliteConnectionHelper`, `SqlitePragmaInterceptor`) for containerized and network-share database mounts while staying on `.NET 10` LTS.
