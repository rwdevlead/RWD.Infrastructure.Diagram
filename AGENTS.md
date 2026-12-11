# AGENTS.md — RWD.Infrastructure.Diagram

This file defines the project instructions, conventions, and operational workflows for AI agents working in this repository.

---

## 1. Project Overview & Architecture

- **Project:** RWD.Infrastructure.Diagram (InfraDraw)
- **Purpose:** Lightweight, self-hosted infrastructure documentation and network visualization tool.
- **Tech Stack:**
  - **Backend:** .NET 10 Minimal API, C#, Entity Framework Core with SQLite provider.
  - **Frontend:** React (Vite), TypeScript, Zustand, Vanilla CSS, Cytoscape.js (`react-cytoscapejs`).
  - **Deployment:** Multi-stage Docker container serving both ASP.NET Minimal API and React static SPA files.

---

## 2. Directory Map & Key Files

- `src/Backend/RWD.Infrastructure.Diagram.Core`: Domain models (`Entities/BaseEntity`, Hardware, VM, App, Storage, Network, Share, Relationship, MapLayout, Document) and repository interfaces.
- `src/Backend/RWD.Infrastructure.Diagram.Infrastructure`: EF Core `AppDbContext`, repository implementations, and migrations.
- `src/Backend/RWD.Infrastructure.Diagram.Api`: Minimal API route endpoints, Swagger configuration, SPA static file hosting, `Program.cs`.
- `src/Frontend`: React Vite SPA client source.
- `test/`: Unit and integration test suites.
- `Dockerfile` & `docker-compose.yml`: Multi-stage unified container setup.
- `Makefile`: Orchestration targets for dev runs, builds, tests, and Docker.
- `.agents/standards/`: Mandatory workflow, coding, git/PR, and documentation standards.
- `.agents/memory/`: Project long-term context (`PROJECT_CONTEXT.md`) and session handoff (`AI_HANDOFF.md`).
- `.agents/skills/`: Agent skills (`/commit-cleanup`, `/create-pr`, `/generate-docs`, `/handoff`, `/project-ai-refresh`, `/project-ai-setup`, `/refactor-code`, `/review`).

---

## 3. Verified Build & Run Commands

- **Backend Build:** `dotnet build RWD.Infrastructure.Diagram.sln`
- **Frontend Build:** `cd src/Frontend && npm run build`
- **Tests:** `make test` (`test-backend` and `test-frontend`)
- **Orchestration:** Use targets defined in `Makefile` (e.g. `make run-backend`, `make run-frontend`, `make docker-build`).

---

## 4. Working Principles & Standards

All agents must follow the standards located in `.agents/standards/`:
- **Git & PR Standards:** Refer to [.agents/standards/git-and-pr-standards.md](.agents/standards/git-and-pr-standards.md). Branch protection prohibits direct commits to `main`. Follow Conventional Commits, provide squash-merge commit logs, and create/prepare PRs via `gh` (or git fallback) with server-side completion.
- **Workflow Standards:** Refer to [.agents/standards/workflow-standards.md](.agents/standards/workflow-standards.md). Follow the 5-phase SDLC (`Orient` -> `Plan` -> `Execute` -> `Verify` -> `Hand Off`).
- **Coding Standards:** Refer to [.agents/standards/coding-standards.md](.agents/standards/coding-standards.md). Maintain Clean Architecture / DDD-lite patterns and repository abstractions. No microservices or CQRS.
- **Documentation Standards:** Refer to [.agents/standards/documentation-standards.md](.agents/standards/documentation-standards.md) and [.agents/standards/code-documentation-standards.md](.agents/standards/code-documentation-standards.md). Public C# members require XML doc comments (`/// <summary>`). Write clear, plain-language comments.
- **Memory Policy:** Refer to [.agents/standards/memory-policy.md](.agents/standards/memory-policy.md). Maintain `.agents/memory/PROJECT_CONTEXT.md` for durable facts and `.agents/memory/AI_HANDOFF.md` for active session state and tasks.
- **Questions Are Inquiries, Not Edits:** Answer questions and propose actions before making changes; do not execute edits on questions alone.
- **Strict Scope Control:** Do not refactor code outside the defined scope of the instruction without explicit user permission.
- **Selective Verification:** When changes are strictly limited to comments or documentation, running builds and unit tests is unnecessary.

---

## 5. Session Workflow

1. **Startup:** Read `.agents/memory/AI_HANDOFF.md` and `.agents/memory/PROJECT_CONTEXT.md` to restore context and understand active tasks.
2. **Execution:** Work on the next prioritized task from `AI_HANDOFF.md`. Keep changes tight and verified.
3. **Completion & Handoff:** Update `.agents/memory/AI_HANDOFF.md` (or run `/handoff`) to leave a clean state for the next session.
