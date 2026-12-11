# AI_HANDOFF.md — Active Session Handoff

## Current Objective
Transition workspace to RWD.Ai.Stack standards, retire legacy instructions and prompt files, and establish an actionable task backlog for testing, CI/CD, contributor readiness, and release prep.

## Current Status
Test & Quality Suite is established. Backend xUnit and Frontend Vitest suites are operational and wired to `Makefile`. Standards and memory in `.agents/` are fully tailored to this repository.

## Active Tasks
| Task | Status | Notes |
| :--- | :--- | :--- |
| Migrate workspace to RWD.Ai.Stack framework | Complete | Copied `.agents/standards`, `.agents/templates`, `.agents/skills`, created `PROJECT_CONTEXT.md` and `AI_HANDOFF.md`. |
| Modernize root `AGENTS.md` | Complete | Updated to be lean, token-efficient, and reference `.agents/` standards and memory. |
| Archive / cleanup legacy `instructions/` & `prompts/` | Complete | Removed legacy folders; migrated roadmap prompts into structured backlog. |
| Tailor `.agents/` standards & links to repo | Complete | Fixed file links, replaced framework-specific dual-layer rules with project build & verification standards. |
| **Work Stream 1: Test & Quality Suite** | Complete | Scaffolded xUnit test project in `test/Backend/RWD.Infrastructure.Diagram.Tests`; configured Vitest/RTL in `src/Frontend`; integrated with `Makefile` (`make test`). |
| **Work Stream 2: CI/CD & Publishing** | Pending | Setup GitHub Actions CI (builds, tests, `dotnet restore` audit, `npm audit`, lint); setup GHCR release publishing workflow. |
| **Work Stream 3: Open Source & Contributor Readiness** | Pending | Create `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `SECURITY.md`, `SUPPORT.md`, `LICENSE`, `ROADMAP.md`, `CHANGELOG.md`; polish `README.md`. |
| **Work Stream 4: Community Growth & Adoption** | Pending | Plan website/docs portal, tutorials, getting started guide, and FAQ. |
| **Work Stream 5: Release Verification & Documentation** | Pending | Run `/review` audit, `/generate-docs` synchronization, and `/commit-cleanup` before production release. |

## Recent Progress
- Reviewed and conformed `.agents/standards/` (`workflow-standards.md`, `coding-standards.md`, `documentation-standards.md`) and skill/template links to `RWD.Infrastructure.Diagram`.
- Scaffolded backend test suite `RWD.Infrastructure.Diagram.Tests` (.NET 10 xUnit + Moq + EF Core InMemory) testing domain models and repository patterns.
- Configured frontend test suite with Vitest, `@testing-library/react`, and `jsdom` in `src/Frontend`.
- Added test targets (`test`, `test-backend`, `test-frontend`) to the root `Makefile` and verified all tests pass (`make test`).
- Configured project permission settings in `settings.json` and `.agents/settings.json` to auto-allow project `ls` commands.
- Refreshed `.agents/` assets from `RWD.Ai.Stack`: added `/create-pr`, `/project-ai-setup`, and `/project-ai-refresh` skills; updated `/commit-cleanup` with branch guard and push choice; added `git-and-pr-standards.md`, commit and PR templates (with squash-merge changelog and What's New / What Changed split), examples, and `.github/pull_request_template.md`.

## Immediate Next Action
Begin **Work Stream 2 (CI/CD & Publishing)**: Create `.github/workflows/ci.yml` to run backend and frontend builds, tests, and security audits on pull requests and pushes to main.
