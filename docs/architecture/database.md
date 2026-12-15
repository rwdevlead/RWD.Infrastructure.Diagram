# Database Architecture

Persistence uses **SQLite** via **Entity Framework Core** (`AppDbContext` in `src/Backend/RWD.Infrastructure.Diagram.Infrastructure/Persistence/AppDbContext.cs`). Migrations run automatically on startup via `ctx.Database.Migrate()`.

---

## Entities (`AppDbContext` DbSets)

All entities inherit from `BaseEntity` (`Id`, `CreatedAt`, `UpdatedAt`):

| DbSet | Entity | Purpose |
| :--- | :--- | :--- |
| `Hardwares` | `Hardware` | Physical servers/hosts. |
| `VirtualMachines` | `VirtualMachine` | VMs linked to physical hardware. |
| `Apps` | `App` | Applications/services hosted on hardware or VMs. |
| `StoragePools` | `Storage` | Storage pools attached to hardware or VMs. |
| `NetworkShares` | `NetworkShare` | Shared folders hosted on storage pools. |
| `Networks` | `Network` | Subnets, VLANs, gateways, and display colors. |
| `NetworkMembers` | `NetworkMember` | Junction linking entities to networks with IP addresses. |
| `Relationships` | `Relationship` | Directed dependencies between entities on the map. |
| `MapLayouts` | `MapLayout` | Persisted X/Y node coordinates for the diagram. |
| `Documents` | `Document` | Hierarchical Markdown wiki pages. |

---

## Share-Safe SQLite Configuration

Configured by `SqliteConnectionHelper` and `SqlitePragmaInterceptor` for container volumes and SMB/NFS mounts:

| Setting / Env Var | Default | Purpose |
| :--- | :--- | :--- |
| `DATABASE_URL` | `data/homelab-hub.db` (Dev) / `/data/homelab-hub.db` (Prod) | Supports `sqlite:///...` URIs, raw file paths, or full connection strings. |
| `DATABASE_POOLING` | `false` | Disables connection pooling so file locks release promptly on network shares. |
| `DATABASE_JOURNAL_MODE` | `DELETE` | Allowlisted (`DELETE`, `TRUNCATE`, `PERSIST`, `MEMORY`, `WAL`, `OFF`); defaults to `DELETE` to avoid `-shm`/`-wal` mmap locking issues on SMB/NFS. |
| `DATABASE_BUSY_TIMEOUT_MS` | `10000` | Sets `PRAGMA busy_timeout` to tolerate higher share I/O latency. |
| `PRAGMA foreign_keys` | `ON` | Enforced per connection by `SqlitePragmaInterceptor`. |
