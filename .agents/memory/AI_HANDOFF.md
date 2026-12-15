# AI_HANDOFF.md — Active Session Handoff

## Current Objective
Ship transactional `/api/inventory/import` and `WebApplicationFactory` API integration tests (`feat/transactional-import-tests`), then run release & test/debug container deployment.

## Current Status
On branch `feat/transactional-import-tests` with transactional `/api/inventory/import` (`RollbackAsync(CancellationToken.None)` on `DbUpdateException`), 5 new real-SQLite `WebApplicationFactory<Program>` integration tests, and this handoff ready to commit and PR. All 26 backend tests, 4 frontend tests, and `dotnet format --verify-no-changes` pass.

## Active Tasks
| Task | Status | Notes |
| :--- | :--- | :--- |
| **Work Stream 1: Test & Quality Suite** | Complete | xUnit backend suite (21 tests) and Vitest/RTL frontend suite (4 tests) wired to `make test`. |
| **Work Stream 2: CI/CD & Publishing** | Complete | `ci.yml`, `release.yml` (`release-please`), and `publish.yml` (GHCR multi-arch); `ci.yml` hardened with `permissions: contents: read`. |
| **Work Stream 3: Open Source & Contributor Readiness** | Complete | Merged via PR #26 (`CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `SECURITY.md`, `SUPPORT.md`, `ROADMAP.md`). |
| **Work Stream 4: Community Growth & Adoption** | Closed (Moved) | Moved to a separate repository; closed here. |
| **Work Stream 5: Release Verification & Documentation** | Complete | Merged via PR #29 (`b495678`); docs synchronized and reviewed. |
| **Repository transfer & `v1.0.0` release** | Complete | Moved to `RealWorldDevelopers/RWD.Infrastructure.Diagram`, local `origin` updated, PR #24 merged (`v1.0.0` tagged). |
| **Security hardening & CodeQL ruleset** | Complete | PR #27 merged (`ci.yml` permissions, `Applications.tsx` URL scheme validation, non-root Compose docs); Terraform `github_repository_ruleset` applied on `main` (0 open alerts). |
| **Legacy file cleanup** | Complete | Removed `project-notes/` and duplicate root `settings.json` via PR #28 (`19e24e6`). |
| **Post-`1.0.0`: Transactional `/api/inventory/import` & API integration tests** | Complete | Wrapped `POST /api/inventory/import` in an EF Core transaction (`RollbackAsync(CancellationToken.None)`) and added 5 `WebApplicationFactory<Program>` tests on `feat/transactional-import-tests`. |
| **Run release & test/debug deployment** | Pending | Run release workflow and test/debug container deployment end-to-end. |
| **Roadmap: Reverse-proxy deployment examples** | Pending | Add Caddy, Nginx, and Traefik examples (`ROADMAP.md`). |
| **Roadmap: Export/import ergonomics & diagram filtering/presets** | Pending | Schema validation on import, diagram filtering/grouping, and layout presets (`ROADMAP.md`). |

## Recent Progress
- Updated local git `origin` to `git@github.com:RealWorldDevelopers/RWD.Infrastructure.Diagram.git` and confirmed PR #26 (`docs/open-source-readiness`) merged.
- Merged PR #24 (`chore(main): release 1.0.0`) publishing `v1.0.0`.
- Ran `/security-scan`, resolved all 3 CodeQL `actions/missing-workflow-permissions` alerts in `.github/workflows/ci.yml`, added `isSafeHttpUrl` validation in `src/Frontend/src/pages/Applications.tsx`, documented non-root `user:` execution in `docker-compose.yml`, `README.md`, and `docs/installation.md`, and merged via PR #27 (`e1d049b`).
- Configured GitHub `main` branch ruleset via Terraform (requiring `CI` checks + CodeQL High/Critical gating using GitHub Default Setup).
- Installed `.NET 10.0` SDK side-by-side with `.NET 11.0.100` locally and verified `make test` passes (21 backend + 4 frontend tests).
- Removed `project-notes/` and duplicate root `settings.json` via PR #28 (`19e24e6`).
- Ran `/generate-docs` and `/review` on `docs/sync-documentation`: populated `docs/user-guide.md` and `docs/architecture/{overview,api,database,frontend}.md`, updated `README.md` Repository Structure, and verified all relative links.
- Deleted 3 stale Dependabot remote branches, removed read-only discovery helpers from `ROADMAP.md`, and added a `Todo List Queries` rule to `AGENTS.md` (include `AI_HANDOFF.md`, `ROADMAP.md`, and `gh issue list`), merged via PR #30 (`8226b2b`).
- Wrapped `POST /api/inventory/import` in an EF Core transaction (`RollbackAsync(CancellationToken.None)` on `DbUpdateException`), added `Microsoft.AspNetCore.Mvc.Testing` (`10.0.12`), exposed `public partial class Program`, and added 5 `WebApplicationFactory<Program>` integration tests in `ApiIntegrationTests.cs` on `feat/transactional-import-tests` (26 backend + 4 frontend tests passing, `dotnet format --verify-no-changes` clean).

## Immediate Next Action
Commit and open a PR for `feat/transactional-import-tests`, merge to `main`, then run release & test/debug container deployment end-to-end.
