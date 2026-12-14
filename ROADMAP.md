# Roadmap

This roadmap outlines the high-level direction for **RWD.Infrastructure.Diagram (InfraDraw)**. Priorities may shift based on community feedback and contributor pull requests.

## Current Baseline (`1.0.0`)

- Self-hosted unified container (.NET 10 Minimal API + React/Vite/Cytoscape.js SPA)
- SQLite persistence with share-safe defaults (`WAL` / `busy_timeout`) and `sqlite:///` URI support
- Inventory & topology modeling for hardware, VMs, apps, storage pools, network shares, subnets, relationships, documents, and map layouts
- Optional container HTTPS/TLS support (`docker-compose.tls.yml` + `make tls-cert`)
- Automated CI, `release-please` versioning, and multi-arch GHCR image publishing (`linux/amd64`, `linux/arm64`)

## Planned Themes

### User & Operator Experience
- Expanded [User Guide](docs/user-guide.md) and interactive diagram walkthroughs
- Additional export/import formats and backup/restore ergonomics
- Enhanced diagram filtering, grouping, and layout presets

### Infrastructure & Integrations
- Optional read-only discovery/sync helpers for homelab inventories
- Improved reverse-proxy deployment examples (Caddy, Nginx, Traefik)

### Quality & Maintainability
- Expanded backend integration tests and frontend component coverage
- Ongoing dependency and security hygiene

## Suggesting Features

Have an idea for InfraDraw? Open an issue on [GitHub Issues](https://github.com/realworlddevelopers/RWD.Infrastructure.Diagram/issues) to discuss it before starting a large pull request.
