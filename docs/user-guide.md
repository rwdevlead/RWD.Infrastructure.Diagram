# User Guide — InfraDraw

**InfraDraw** (`RWD.Infrastructure.Diagram`) is a self-hosted homelab inventory, documentation wiki, and interactive network topology tool.

---

## Navigation & Pages

| Page | Route | Purpose |
| :--- | :--- | :--- |
| **Dashboard** | `/` | High-level inventory counts and quick links across your environment. |
| **Hardware** | `/hardware` | Track physical servers and hosts (hostname, IP/MAC, CPU, RAM, OS, make/model, serial, location). |
| **Virtual Machines** | `/vms` | Document VMs and assign each VM to a parent physical hardware host. |
| **Applications** | `/apps` | Catalog services and web apps with host/VM mapping, port, HTTP/HTTPS flag, and clickable URLs. |
| **Storage** | `/storage` | Manage storage pools and disks attached to hardware or VMs. |
| **Network Shares** | `/shares` | Document SMB/NFS shares hosted on storage pools. |
| **Networks** | `/networks` | Define subnets, VLANs, gateways, colors, and assign hardware/VMs via network memberships. |
| **Topology Map** | `/map` | Interactive Cytoscape.js diagram showing hardware, VMs, apps, storage, networks, and relationships. |
| **Documents** | `/documents` | Hierarchical Markdown wiki for runbooks, setup guides, and configuration notes. |
| **Settings** | `/settings` | Export the full database to JSON or restore from a JSON snapshot. |
| **Help** | `/help` | In-app reference and MIT license/version details. |

---

## Key Workflows

### 1. Modeling Your Infrastructure
1. Add physical servers under **Hardware** (`/hardware`).
2. Add **Virtual Machines** (`/vms`) and link them to their host hardware.
3. Add **Applications** (`/apps`), **Storage** (`/storage`), and **Network Shares** (`/shares`).
4. Define **Networks** (`/networks`) and attach hosts/VMs with their IP addresses.

### 2. Using the Topology Map (`/map`)
- Drag nodes to arrange your diagram; positions persist automatically via `/api/map/layout`.
- Create or remove directed **Relationships** between entities to document dependencies.

### 3. Global Search
- Use the search bar to query across hardware, VMs, applications, storage pools, networks, and documents (`/api/inventory/search`).

### 4. Backup & Restore (`/settings`)
- **Export:** Downloads a complete JSON snapshot of all inventory tables, map layouts, and documents (`/api/inventory/export`).
- **Import:** Restores a previously exported JSON snapshot (`/api/inventory/import`), replacing existing data. Always export a backup before importing.
