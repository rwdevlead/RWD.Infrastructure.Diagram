# Installation Guide

This guide covers deploying **RWD.Infrastructure.Diagram (InfraDraw)** using the pre-built multi-architecture container image (`linux/amd64`, `linux/arm64`) published to GitHub Container Registry (GHCR), or building from source.

---

## Option 1: Pre-Built Container Image (GHCR)

Pre-built images are published to GHCR on each release:

```text
ghcr.io/realworlddevelopers/rwd.infrastructure.diagram:latest
```

### Quick Start with `docker run`

```bash
mkdir -p data

docker run -d \
  --name infradraw \
  -p 8080:8080 \
  -e DATABASE_URL=sqlite:///data/homelab-hub.db \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -v "$(pwd)/data:/data" \
  --restart unless-stopped \
  ghcr.io/realworlddevelopers/rwd.infrastructure.diagram:latest
```

Open **`http://localhost:8080`** in your browser.

### Using Docker Compose

Create a `docker-compose.yml` file:

```yaml
services:
  app:
    image: ghcr.io/realworlddevelopers/rwd.infrastructure.diagram:latest
    container_name: infradraw
    ports:
      - "8080:8080"
    environment:
      - DATABASE_URL=sqlite:///data/homelab-hub.db
      - ASPNETCORE_ENVIRONMENT=Production
    volumes:
      - ./data:/data
    restart: unless-stopped
```

Start the service:

```bash
docker compose up -d
```

### Upgrading

```bash
docker compose pull
docker compose up -d
```

> [!NOTE]
> Your SQLite database is persisted in `./data/homelab-hub.db` on the host, so container upgrades preserve your inventory and diagrams.

---

## Option 2: Build from Source

```bash
git clone https://github.com/realworlddevelopers/RWD.Infrastructure.Diagram.git
cd RWD.Infrastructure.Diagram

make docker-build
make docker-up
```

Open **`http://localhost:8080`** in your browser.

---

## Optional HTTPS / TLS

HTTP on port `8080` is the zero-config default (recommended when running behind a reverse proxy such as Caddy, Nginx, or Traefik).

To terminate TLS directly in the container:

```bash
# Generate a local certificate in ./certs (prefers mkcert, falls back to openssl)
make tls-cert

# Start with HTTPS enabled on port 8081 (HTTP on 8080 redirects to 8081)
make docker-up-tls
```

Open **`https://localhost:8081`**. See [docker-compose.tls.yml](../docker-compose.tls.yml) to customize certificate paths or use a `.pfx` bundle.

---

## Troubleshooting & Support

- Ensure the host `./data` directory is writable by the container process.
- To run the container as a non-root user, set `user: "${UID:-1000}:${GID:-1000}"` in `docker-compose.yml` (or pass `--user "$(id -u):$(id -g)"` to `docker run`) and ensure `./data` and any mounted TLS certificates are accessible to that UID/GID.
- See [README.md](../README.md) for local development setup and [SUPPORT.md](../SUPPORT.md) if you need help.
