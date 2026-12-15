# RWD Infrastructure Diagram

A lightweight, self-hosted infrastructure documentation and topology visualization platform designed for homelabs and small networks.

---

## 1. Project Overview
RWD Infrastructure Diagram provides an interactive inventory database and network visualization dashboard. It allows users to document physical hardware hosts, virtual machines, containerized applications, storage pools, network shares, and custom subnets. It generates a live, editable Cytoscape network diagram map representing these relationships.

## 2. Purpose and Goals
* **Automated & Interactive Visualization**: Keep track of running VMs, storage pools, and subnet VLAN associations on an interactive map.
* **Unified SPA Server**: Serve the React web UI and .NET 10 Web API together inside a single, low-overhead container.
* **Clean Architecture**: Decouple domain models, generic persistence interfaces, and controllers for future extensibility.
* **Local Persistence**: Rely on SQLite for minimal configuration and zero external database management.

## 3. Architecture Overview
The application is designed using Clean Architecture principles:
* **Core**: Houses domain models (`Hardware`, `VirtualMachine`, `App`, `StoragePool`, `NetworkShare`, `Network`, `Document`, `MapLayout`) and generic unit of work/repository interfaces.
* **Infrastructure**: Implements Entity Framework Core repositories for SQLite data access and schemas migrations.
* **Api**: Exposes Minimal API endpoints (routing CRUD commands, exports, imports, and topology layouts) and serves the compiled React SPA static assets from `wwwroot`.
* **Frontend**: React application built with TypeScript, Vite, Zustand, and Cytoscape.js.

## 4. Prerequisites
* **Docker Desktop** (or **OrbStack** / **Colima**) for containerized deployments.
* **.NET 10 SDK** (for local backend development).
* **Node.js 20** & **npm** (for local frontend development).

## 5. Installation

### Pre-Built Container (GHCR)
Pull and run the multi-arch container image (`linux/amd64`, `linux/arm64`) without cloning the repository:
```bash
docker run -d \
  --name infradraw \
  -p 8080:8080 \
  -e DATABASE_URL=sqlite:///data/homelab-hub.db \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -v "$(pwd)/data:/data" \
  --restart unless-stopped \
  ghcr.io/realworlddevelopers/rwd.infrastructure.diagram:latest
```
See the full [Installation Guide](docs/installation.md) for Docker Compose, upgrades, and TLS options.

### From Source
Clone the repository:
```bash
git clone https://github.com/realworlddevelopers/RWD.Infrastructure.Diagram.git
cd RWD.Infrastructure.Diagram
```

## 6. Configuration
Configuration is managed via environment variables passed into the container or backend runtime:
* `DATABASE_URL`: Connection string. Defaults to `sqlite:///data/homelab-hub.db` or standard `Data Source=/data/homelab-hub.db`.
* `ASPNETCORE_ENVIRONMENT`: Set to `Development` or `Production`.

## 7. Running the Project
The application includes a root [Makefile](Makefile) for easy operations.

### Production (Docker Single-Container)
To build and start the unified container:
```bash
# Build the unified container
make docker-build

# Start the application in the background
make docker-up

# Stop the container
make docker-down
```
Once started, open your browser and navigate to **`http://localhost:8080`**.

### Optional HTTPS / TLS (Docker)
HTTP on port `8080` is the zero-config default (ideal when running behind a reverse proxy such as Caddy, Nginx, or Traefik). To terminate TLS directly in the container:
```bash
# Generate a local certificate in ./certs (uses mkcert if installed, otherwise self-signed openssl)
make tls-cert

# Start the container with HTTPS enabled
make docker-up-tls
```
Once started, navigate to **`https://localhost:8081`** (HTTP requests on `8080` will redirect to `8081`). See [docker-compose.tls.yml](docker-compose.tls.yml) to customize certificate paths or switch to a `.pfx` bundle.

### Local Development
To run both backend and frontend servers in development mode:
```bash
# Start backend API (runs on http://localhost:5000)
make run-backend

# Start frontend dev server (runs on http://localhost:3000)
make run-frontend
```

## 8. Development Workflow
1. Make backend changes under the `src/Backend` solution.
2. Make frontend changes under `src/Frontend/src`.
3. Verify both projects build locally prior to committing code.

## 9. Testing
Validate builds and run the test suites before committing or building Docker artifacts:
```bash
# Run backend (xUnit) and frontend (Vitest) test suites
make test

# Run dotnet compilation checks
dotnet build RWD.Infrastructure.Diagram.sln

# Run frontend TypeScript and compiler checks
cd src/Frontend && npm run build
```

## 10. Deployment
The application builds a single multi-stage image defined in the root [Dockerfile](Dockerfile).
* **Stage 1**: Compiles the React frontend using Node and outputs static files to `/src/Frontend/dist`.
* **Stage 2**: REST API dependencies are restored, built, and published into `/app/publish`.
* **Stage 3 (Final)**: Copies the published backend API and copies the React assets directly into `./wwwroot` to be served by the .NET hosting engine.

## 11. Repository Structure
```
├── RWD.Infrastructure.Diagram.sln
├── Makefile
├── Dockerfile
├── docker-compose.yml
├── docker-compose.tls.yml
├── .agents/                                           # Project AI memory & settings
├── docs/                                              # Installation, user guide, and architecture docs
│   └── architecture/                                  # Overview, API, database, and frontend architecture
├── src/
│   ├── Backend/
│   │   ├── RWD.Infrastructure.Diagram.Core/           # Entities & interfaces
│   │   ├── RWD.Infrastructure.Diagram.Infrastructure/ # DB context & repository implementations
│   │   └── RWD.Infrastructure.Diagram.Api/            # Minimal API endpoints & Program.cs
│   └── Frontend/                                      # React web application
├── test/                                              # Backend xUnit test suite
└── data/                                              # Default directory for host SQLite files
```

For detailed documentation, see the [User Guide](docs/user-guide.md), [Installation Guide](docs/installation.md), and [Architecture Overview](docs/architecture/overview.md).

## 12. Troubleshooting
* **Swagger Load Exceptions**: Ensure `Swashbuckle.AspNetCore` is pinned to `6.6.2` and no duplicate `Microsoft.AspNetCore.OpenApi` packages are declared in [RWD.Infrastructure.Diagram.Api.csproj](src/Backend/RWD.Infrastructure.Diagram.Api/RWD.Infrastructure.Diagram.Api.csproj).
* **SQLite Write Permissions**: Verify the Docker host maps the `./data` volume with correct write permissions for the container process.
* **Non-Root Container Execution**: To run the container as a non-root host user, uncomment `user: "${UID:-1000}:${GID:-1000}"` in [docker-compose.yml](docker-compose.yml) (or pass `--user "$(id -u):$(id -g)"` to `docker run`) and ensure `./data` (and `./certs` if using TLS) are owned/readable by that UID/GID.

## 13. Contributing & Community
Contributions are welcome! Please review the following before opening an issue or pull request:
* [Contributing Guide](CONTRIBUTING.md) — Local setup, conventions, and PR workflow
* [Code of Conduct](CODE_OF_CONDUCT.md) — Community standards
* [Security Policy](SECURITY.md) — Private vulnerability reporting via GitHub Security Advisories
* [Support](SUPPORT.md) — Where to ask questions and report bugs
* [Roadmap](ROADMAP.md) — Planned themes and direction

## 14. License
This project is licensed under the [MIT License](LICENSE).
