# AI_HANDOFF.md — Active Session Handoff

## Current Objective
Begin post-`1.0.1` roadmap work (GitHub Issue #34: export as PDF, plus `ROADMAP.md` themes).

## Current Status
`v1.0.1` is released and published to GHCR (`:latest`, `:v1.0`, `:1.0`, `:v1.0.1`, `:1.0.1`, `:sha-...`). PR #31 (`feat/transactional-import-tests`), PR #33 (`ci/publish-semver-tags`), and PR #32 (`chore(main): release 1.0.1`) are merged, local Docker deployment is verified and stopped, and Issue #34 (`feat: add export as PDF`) is open.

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
| **Run release & test/debug deployment** | Complete | Local container verified (`health`, SPA, `/api/hardware`, SQLite persistence) and stopped; `v1.0.1` released (PR #32) and published to GHCR with `v`-prefixed and unprefixed semver tags (PR #33). |
| **Issue #34: Export as PDF** | Pending | Open enhancement issue (`feat: add export as PDF`) aligned with `ROADMAP.md`. |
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
- Wrapped `POST /api/inventory/import` in an EF Core transaction (`RollbackAsync(CancellationToken.None)` on `DbUpdateException`), added `Microsoft.AspNetCore.Mvc.Testing` (`10.0.12`), exposed `public partial class Program`, and added 5 `WebApplicationFactory<Program>` integration tests in `ApiIntegrationTests.cs`, merged via PR #31 (`2f5c47b`).
- Updated `.github/workflows/publish.yml` via PR #33 (`1ceb76a`) to publish `latest`, `v<major>.<minor>`, `<major>.<minor>`, `v<major>.<minor>.<patch>`, `<major>.<minor>.<patch>`, and `sha` tags on releases.
- Verified local Docker container (`make docker-build && make docker-up`: `/health`, SPA, `/api/hardware`, `./data/homelab-hub.db`), then stopped with `make docker-down`.
- Re-enabled GitHub Actions PR creation (`can_approve_pull_request_reviews`), merged PR #32 (`74dbe52`), and published `v1.0.1` to GHCR.
- Opened GitHub Issue #34 (`feat: add export as PDF`).

## Immediate Next Action
Pick up the next prioritized item from `ROADMAP.md` or GitHub Issue #34 (`feat: add export as PDF`).
