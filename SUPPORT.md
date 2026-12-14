# Support

Need help installing, configuring, or using **RWD.Infrastructure.Diagram (InfraDraw)**?

## Documentation

- [README](README.md) — Project overview, architecture, configuration, and local development
- [Installation Guide](docs/installation.md) — Pre-built GHCR Docker container setup, Compose, and optional TLS
- [User Guide](docs/user-guide.md) — Usage workflows and diagram features

## Getting Help via GitHub

All community support and maintainer communication happens through GitHub:

- **Bug Reports & Feature Requests:** Open an issue in the [GitHub Issues](https://github.com/realworlddevelopers/RWD.Infrastructure.Diagram/issues) tracker. Before opening a new issue, please search existing open and closed issues to see if your question or problem has already been addressed.
- **Security Issues:** Do **not** open a public issue. Follow the private reporting process in [SECURITY.md](SECURITY.md).

## Information to Include in Bug Reports

To help maintainers reproduce and resolve issues quickly, please include:
- Deployment method (GHCR pre-built image, local Docker build, or local `.NET 10` + `Vite` dev servers)
- Operating system and Docker/browser version
- Relevant container logs (`make docker-logs` or `docker compose logs`)
- Steps to reproduce the issue
