# Current Objective

Update project planning documentation, roadmap, and memory files to define planned engineering tasks (CI/CD, publishing, testing, and Makefile upgrades) necessary for future production readiness. No active code implementation.

# Current Status

All core features, including the unified single-container Docker packaging, global inventory search, and local user instructions guide page, are fully implemented, building, and running. The root README and Makefile are documented.

# Active Tasks

| Task | Status | Notes |
| :--- | :--- | :--- |
| Initialize `ai-context.md` | Complete | Set up long-term documentation and ADRs. |
| Create `ai-handoff.md` | Complete | Recording current operational state. |
| Migrate workspace to Antigravity standards | Complete | Created `.agents/AGENTS.md` to host project-scoped rules. |
| Implement Infrastructure persistence | Complete | EF Core DbContext, repository implementations, and SQLite config. |
| Implement Minimal API endpoints | Complete | All CRUD routes + search/export/import wired and building. |
| Scaffold React frontend | Complete | Routing, layout shell, API client, Zustand store, CSS design system. |
| Implement Hardware inventory page | Complete | Full CRUD with search, stats, add/edit/delete modals. |
| Implement Virtual Machines page | Complete | Host-association dropdown, resource totals, full CRUD. |
| Implement Services & Apps page | Complete | VM/host selectors, HTTPS toggle, URL display, full CRUD. |
| Implement Storage Pools page | Complete | Filesystem & RAID type dropdowns, usable TB total, full CRUD. |
| Implement Networks & VLANs page | Complete | CIDR subnet, VLAN badge, colour-swatch picker, full CRUD. |
| Implement Documentation Wiki page | Complete | Tree sidebar nav, ReactMarkdown renderer, hierarchy parent selector, full CRUD. |
| Implement Network Shares page | Complete | Standalone CRUD page with SMB/NFS protocol support and storage pool selectors. |
| Implement Cytoscape Network Diagram | Complete | Interactive node topology mapping showing all resource categories, dragging with coordinates auto-saved to backend. |
| Create root Makefile | Complete | Added orchestrator Makefile for easy debug sessions, frontend runs, and Docker commands. |
| Verify Endpoint Proxy & Integration | Complete | Stopped development servers; confirmed backend and frontend routing parity. |
| Formulate unified Docker multi-stage setup | Complete | Compiled React frontend into wwwroot of the published ASP.NET backend inside a single container image. |
| Hook up global search component | Complete | Created `Header.tsx` to query `/api/inventory/search` with dynamic result mapping and routes. |
| Add Help & Instruction Page | Complete | Created `Help.tsx` containing step-by-step guidance on map layout controls, backup steps, and routing configuration. |
| Follow `documentation-policy.md` | Complete | Refactored the root `README.md`, added architectural comments to `Program.cs`, commented all `Makefile` targets, and updated policy guidelines. |

## Future Production Roadmap Tasks (Outstanding)

The following tasks are planned for future sessions and **must be completed** before the project reaches production readiness. No code has been implemented for these yet:

| Roadmap Task | Status | Objectives |
| :--- | :--- | :--- |
| **CI/CD Pipeline (GitHub Actions)** | Planned | Automate backend/frontend build checks, unit tests, dependency vulnerabilities auditing (`dotnet restore` auditing, `npm audit`), ESLint formatting, required PR status checks, and release tagging on merge. |
| **Container Publishing** | Planned | Add release pipeline to publish built multi-stage image to **GHCR** (and optionally Docker Hub) on release/tags. Provide documentation on pull/run steps, env variables, volumes, ports mapping, run snippets, and upgrade procedures. |
| **Unit Testing Workstream** | Planned | Add C# unit tests using xUnit/NUnit and Coverlet in `test/Backend/RWD.Infrastructure.Diagram.Tests`. Add frontend components/utilities unit tests using Vitest and React Testing Library. Hook both suites to local Makefile targets and CI actions. |
| **Makefile Targets Upgrades** | Planned | Extend root Makefile to include targets: `build`, `test`, `test-backend`, `test-frontend`, `lint`, `security`, `docker-build`, `docker-run`, and `release`. |

# Current Focus

Project roadmap planning and long-term memory updates.

# Recent Progress

- Completely updated [project-plan.md](file:///Users/ka8kgj/Documents/Source/RWD.Infrastructure.Diagram/project-notes/project-plan.md) with a new Section 6 mapping the planned engineering tasks (CI/CD, container publishing, testing workstream, and Makefile requirements).
- Documented planned roadmap workstreams inside long-term memory file [ai-context.md](file:///Users/ka8kgj/Documents/Source/RWD.Infrastructure.Diagram/instructions/ai-context.md).
- Updated [ai-handoff.md](file:///Users/ka8kgj/Documents/Source/RWD.Infrastructure.Diagram/instructions/ai-handoff.md) to record roadmap details and ensure the next session inherits outstanding items for production readiness.

# Files Recently Modified

- **`project-notes/project-plan.md`**: Appended future roadmap targets.
- **`instructions/ai-context.md`**: Synced planned features.
- **`instructions/ai-handoff.md`**: Recorded outstanding roadmap tasks.

# Important Discoveries

- The code compilation checks locally and multi-stage Docker builds pass cleanly, giving a stable platform to build tests and CI/CD pipelines in subsequent sessions.

# Blockers

- None.

# Testing Status

- **Completed Tests**:
  - `dotnet build RWD.Infrastructure.Diagram.sln` — successful.
  - `npm run build` — successful.
  - Local multi-stage Docker container validation run — successful.

# Next Actions

1. Initialize the unit testing project structure (`test/Backend/...`) in the next implementation session.
2. Draft the GitHub Actions YAML workflows for CI validation.

# Risks

- None.

# Questions Requiring Answers

- None.

# Recommended Starting Point for Next Session

- **First recommended action**: Begin the Unit Testing workstream by setting up the xUnit/NUnit project structure under `test/Backend/RWD.Infrastructure.Diagram.Tests` and adding Vitest setup to the frontend directory.
