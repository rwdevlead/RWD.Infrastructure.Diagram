# Security Policy

## Supported Versions

Security fixes are applied to the latest state on the `main` branch and included in the next release.

| Version | Supported          |
| ------- | ------------------ |
| `main`  | :white_check_mark: |
| `1.x`   | :white_check_mark: |

---

## Reporting a Vulnerability

**Please do not report security vulnerabilities through public GitHub issues.**

Instead, please report them privately using **GitHub Security Advisories** (the **Security** tab -> **Report a vulnerability** on this repository).

When submitting a report, please include:
- A clear description of the issue and potential impact
- Steps to reproduce or a minimal proof of concept
- Any suggested fix or mitigation if known

You can expect an initial response through the GitHub advisory thread.

---

## Security Scope

**RWD.Infrastructure.Diagram (InfraDraw)** is a self-hosted infrastructure documentation and network visualization platform running an ASP.NET Core (.NET 10) Minimal API + React SPA with SQLite persistence. Relevant security boundaries include:
- API input validation, serialization, and SQLite persistence (`DATABASE_URL` / EF Core)
- Import/export parsing and topology payload handling
- Optional container TLS termination (`docker-compose.tls.yml`) and reverse proxy headers
- Container image configuration and non-root/volume permissions
