# AI_HANDOFF.md — Active Session Handoff

## Current Objective
Deliver CI/CD & publishing workflows, open-source contributor readiness, community documentation, and release verification for InfraDraw, while keeping project AI guidance aligned with the `rwd-ai-stack` plugin.

## Current Status
On `main` at `53c016b` (PR #23 `feat/optional-tls` merged). Enabled GitHub Actions PR creation (`can_approve_pull_request_reviews: true`), unblocking `release-please`—PR #24 (`chore(main): release 1.0.0`) is open on GitHub and will remain open until after the repository transfer. Backend target remains `.NET 10` LTS.

## Active Tasks
| Task | Status | Notes |
| :--- | :--- | :--- |
| Migrate workspace to RWD.Ai.Stack framework | Complete | Copied `.agents/standards`, `.agents/templates`, `.agents/skills`, created `PROJECT_CONTEXT.md` and `AI_HANDOFF.md`. |
| Modernize root `AGENTS.md` | Complete | Updated to be lean, token-efficient, and reference `.agents/` standards and memory. |
| Archive / cleanup legacy `instructions/` & `prompts/` | Complete | Removed legacy folders; migrated roadmap prompts into structured backlog. |
| Tailor `.agents/` standards & links to repo | Complete | Fixed file links, replaced framework-specific dual-layer rules with project build & verification standards. |
| **Work Stream 1: Test & Quality Suite** | Complete | Scaffolded xUnit test project in `test/Backend/RWD.Infrastructure.Diagram.Tests`; configured Vitest/RTL in `src/Frontend`; integrated with `Makefile` (`make test`). |
| **Work Stream 2: CI/CD & Publishing** | Complete | Setup GitHub Actions CI (`ci.yml`: builds, tests, `dotnet format`, ESLint, NuGet/npm audit, Docker build check); setup `release-please` versioning (`release.yml`) chained to GHCR multi-arch publishing (`publish.yml`). |
| **Work Stream 3: Open Source & Contributor Readiness** | Complete | Created `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `SECURITY.md`, `SUPPORT.md`, and `ROADMAP.md` (with GitHub-only contact/advisory flow); updated `README.md` and `docs/installation.md` with `realworlddevelopers` URLs and GHCR pre-built container install/usage guide on `docs/open-source-readiness`. |
| **Work Stream 4: Community Growth & Adoption** | Closed (Moved) | Moved to a different repository; closed here. |
| **Work Stream 5: Release Verification & Documentation** | Pending | Run `/review` audit, `/generate-docs` synchronization, and `/commit-cleanup` before production release. |
| License appropriately | Complete | Added MIT `LICENSE` (`Real World Developers`), `"license": "MIT"` in `src/Frontend/package.json`, `## 14. License` in `README.md`, and OCI `org.opencontainers.image.licenses="MIT"` + `COPY LICENSE /app/LICENSE` in `Dockerfile`; merged into `main` via PR #21 (`03441e0`). |
| Display MIT license notice in frontend UI and `docker-up` URL | Complete | Added MIT copyright/license notice to `Settings.tsx`, `Sidebar.tsx`, and `Help.tsx`, and echoed `http://localhost:8080` in `Makefile` `docker-up`; merged into `main` via PR #22 (`e6a1b90`). |
| Add optional HTTPS/TLS Docker support | Complete | Added `docker-compose.tls.yml`, `certs/` in `.gitignore`, conditional `UseHttpsRedirection()` in `Program.cs`, `tls-cert` (`mkcert` + `openssl` fallback) & `docker-up-tls` in `Makefile`, and docs in `README.md` on `feat/optional-tls`; verified `https://localhost:8081` browser trust via `mkcert -install`. |
| Fix `sqlite:///` path resolution and add share-safe SQLite defaults | Complete | Added `SqliteConnectionHelper`, `SqlitePragmaInterceptor`, `Program.cs` wiring, and `SqliteConnectionHelperTests`; merged into `main` via PR #20 (`639bee1`). |
| Migrate `.agents/` to use the `rwd-ai-stack` Antigravity plugin | Complete | Removed redundant `.agents/{skills,standards,templates,examples}` and `.agents/README.md`; updated `AGENTS.md` to reference `rwd-ai-stack` plugin; preserved `.agents/memory/*`, `.agents/settings.json`, and `.github/pull_request_template.md`. |

## Recent Progress
- Reviewed and conformed `.agents/standards/` (`workflow-standards.md`, `coding-standards.md`, `documentation-standards.md`) and skill/template links to `RWD.Infrastructure.Diagram`.
- Scaffolded backend test suite `RWD.Infrastructure.Diagram.Tests` (.NET 10 xUnit + Moq + EF Core InMemory) testing domain models and repository patterns.
- Configured frontend test suite with Vitest, `@testing-library/react`, and `jsdom` in `src/Frontend`.
- Added test targets (`test`, `test-backend`, `test-frontend`) to the root `Makefile` and verified all tests pass (`make test`).
- Configured project permission settings in `settings.json` and `.agents/settings.json` to auto-allow project `ls` commands.
- Refreshed `.agents/` assets from `RWD.Ai.Stack`: added `/create-pr`, `/project-ai-setup`, and `/project-ai-refresh` skills; updated `/commit-cleanup` with branch guard and push choice; added `git-and-pr-standards.md`, commit and PR templates (with squash-merge changelog and What's New / What Changed split), examples, and `.github/pull_request_template.md`.
- Migrated `.agents/` to the `rwd-ai-stack` Antigravity plugin on branch `chore/migrate-rwd-ai-stack-plugin`: removed redundant local copies of skills, standards, templates, and examples, and updated `AGENTS.md` to reference the plugin.
- Completed Work Stream 2 on `ci/lint-and-workflows` (PR #13): added Frontend ESLint + fixed lint/tsc issues, ran `dotnet format`, added `.github/workflows/ci.yml`, `release-please` (`release.yml`), and GHCR auto-publishing (`publish.yml` via `workflow_call`).
- Consolidated frontend dependency updates (PR #17) and upgraded `vite` 8.4.2 / `vitest` 5.1.2 (PR #19), resolving all npm audit vulnerabilities (0 remaining).
- Closed Work Stream 4 (moved to a separate repository) and marked Work Stream 3 as waiting on repository transfer to `realworlddevelopers`.
- Added `License appropriately` to active tasks.
- Fixed `sqlite:///` URI path resolution (`sqlite:///data/homelab-hub.db` → `/data/homelab-hub.db`) and added share-safe SQLite defaults (`SqliteConnectionHelper`, `SqlitePragmaInterceptor`, and `SqliteConnectionHelperTests`) and merged via PR #20 (`639bee1`); decided to keep target framework on `.NET 10` LTS.
- Added MIT `LICENSE` (`Real World Developers`), updated `src/Frontend/package.json`, `README.md`, and `Dockerfile` (OCI license label + `/app/LICENSE`) and merged via PR #21 (`03441e0`).
- Added MIT copyright/license notices to `Settings.tsx`, `Sidebar.tsx`, and `Help.tsx`, and added `http://localhost:8080` output to `make docker-up`; merged via PR #22 (`e6a1b90`).
- Implemented optional HTTPS/TLS on branch `feat/optional-tls` (verified `https://localhost:8081` browser trust via `mkcert -install`) and merged via PR #23 (`53c016b`).
- Enabled GitHub Actions PR creation (`can_approve_pull_request_reviews: true`) and re-ran `release-please`, opening PR #24 (`chore(main): release 1.0.0`).
- Completed Work Stream 3 on `docs/open-source-readiness`: added `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `SECURITY.md`, `SUPPORT.md`, and `ROADMAP.md` (aligned with `RWD.Poker.Clock` GitHub-only contact/advisory conventions), and updated `README.md` and `docs/installation.md` with `realworlddevelopers` URLs and GHCR container install instructions.

## Immediate Next Action
Merge `docs/open-source-readiness` via PR, then transfer the repository to `realworlddevelopers` on GitHub (and update local git remote), keeping Release Please PR #24 open during the transfer. Finally, run **Work Stream 5** (`/review`, `/generate-docs`, `/commit-cleanup`) before merging PR #24 to publish `1.0.0`.
