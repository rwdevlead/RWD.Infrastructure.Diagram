# Contributing to RWD.Infrastructure.Diagram (InfraDraw)

Thank you for your interest in contributing to **RWD.Infrastructure.Diagram** (**InfraDraw**)!

## Ways to Contribute

- **Report a bug:** Open an issue on GitHub with clear reproduction steps and environment details.
- **Suggest an enhancement:** Open an issue describing the use case and proposed behavior.
- **Submit a pull request:** Fork the repository, create a branch, and open a PR for review.

All communication with maintainers happens through GitHub Issues, Pull Requests, and Security Advisories.

---

## Local Development Setup

Prerequisites:
- **.NET 10 SDK**
- **Node.js 20+** and **npm**
- **Docker Desktop** (or OrbStack / Colima) for container testing

```bash
# Start backend API in development mode (http://localhost:5000)
make run-backend

# Start Vite React frontend dev server (http://localhost:3000)
make run-frontend
```

Before opening a pull request, verify all builds, linters, and tests pass locally:

```bash
# Build backend & frontend
dotnet build RWD.Infrastructure.Diagram.sln
cd src/Frontend && npm run build && npm run lint

# Run backend (xUnit) and frontend (Vitest) test suites
make test
```

---

## Project Conventions

1. **Clean Architecture Separation:** Keep domain models and repository interfaces in `src/Backend/RWD.Infrastructure.Diagram.Core`, EF Core/SQLite implementations in `Infrastructure`, Minimal API endpoints in `Api`, and React UI in `src/Frontend`.
2. **Documentation & Comments:** Public C# members require XML doc comments (`/// <summary>`). Write short, plain-language comments explaining *why* rather than restating code.
3. **Testing:** Add or update xUnit tests in `test/Backend/RWD.Infrastructure.Diagram.Tests` for backend changes and Vitest tests in `src/Frontend` for frontend changes.
4. **Documentation Sync:** Update `README.md`, `docs/`, or the in-app Help view when user-facing behavior or workflows change.

---

## Branch & Commit Guidelines

- **Never commit directly to `main`.** Always create a dedicated branch (e.g., `feat/<topic>`, `fix/<topic>`, `docs/<topic>`).
- Use [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `docs:`, `chore:`, `refactor:`, `test:`).
- Complete the checklist in [the pull request template](.github/pull_request_template.md) when opening your PR.

---

## Code of Conduct

Please review and follow our [Code of Conduct](CODE_OF_CONDUCT.md) in all project spaces.
