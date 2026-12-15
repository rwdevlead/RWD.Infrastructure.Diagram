# API Architecture

The backend is a **.NET 10 Minimal API** defined in [Program.cs](../../src/Backend/RWD.Infrastructure.Diagram.Api/Program.cs) with endpoint modules under `src/Backend/RWD.Infrastructure.Diagram.Api/Endpoints/`.

---

## Route Groups

| Prefix | Tag | File | Purpose |
| :--- | :--- | :--- | :--- |
| `/health` | Health | `Program.cs` | Service health check (`MapHealthChecks`). |
| `/api/hardware` | Hardware | `HardwareEndpoints.cs` | CRUD for physical servers/hosts. |
| `/api/vms` | Virtual Machines | `VirtualMachineEndpoints.cs` | CRUD for virtual machines. |
| `/api/apps` | Applications | `AppEndpoints.cs` | CRUD for applications/services. |
| `/api/storage` | Storage | `StorageEndpoints.cs` | CRUD for storage pools. |
| `/api/shares` | Network Shares | `NetworkShareEndpoints.cs` | CRUD for SMB/NFS shares. |
| `/api/networks` | Networks | `NetworkEndpoints.cs` | CRUD for subnets/VLANs. |
| `/api/network-members` | Network Members | `NetworkEndpoints.cs` | Manage entity-to-network memberships and IPs. |
| `/api/documents` | Documents | `DocumentEndpoints.cs` | CRUD for hierarchical Markdown documents. |
| `/api/map` | Map | `MapEndpoints.cs` | Graph topology data, relationships, and saved node X/Y layouts. |
| `/api/inventory` | Inventory | `InventoryEndpoints.cs` | Cross-entity search (`/search`), JSON export (`/export`), and JSON import (`/import`). |

---

## Conventions & Middleware

- **Response Envelope:** Endpoints return `ApiResponse<T>.Ok(data)` or `ApiResponse<T>.Fail(message)` (`{"data": ...}` / `{"error": ...}`).
- **OpenAPI / Swagger:** Enabled in `Development` via `Swashbuckle.AspNetCore` (`6.6.2`) at `/swagger`.
- **CORS:** `DevCors` policy allows `http://localhost:5173` and `http://localhost:3000` in `Development`; production runs same-origin.
- **HTTPS Redirection:** Enabled conditionally when `ASPNETCORE_URLS` contains `https://` or `ASPNETCORE_HTTPS_PORT` is set.
