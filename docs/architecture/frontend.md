# Frontend Architecture

The frontend is a **React 18 + TypeScript + Vite** single-page application in `src/Frontend/`.

---

## Tech Stack

- **Routing:** `react-router-dom` v7 (`src/Frontend/src/App.tsx`) wrapped in a shared `Layout` shell (`Sidebar` + page outlet).
- **State Management:** `zustand` (`src/Frontend/src/store/`) for shared inventory state and API actions.
- **HTTP Client:** `axios` (`src/Frontend/src/api/`) communicating with `/api/*` endpoints.
- **Topology Visualization:** `cytoscape` and `react-cytoscapejs` (`src/Frontend/src/pages/Map.tsx`).
- **Markdown Wiki:** `react-markdown` v9 (`src/Frontend/src/pages/Documents.tsx`) with default HTML escaping.
- **Styling:** Vanilla CSS (`src/Frontend/src/index.css`) with CSS custom properties.
- **Testing & Linting:** `vitest` + `@testing-library/react` (`jsdom`) and `eslint`.

---

## Directory Layout (`src/Frontend/src/`)

- `api/`: Typed API client and DTO interfaces (`types.ts`).
- `components/`: Shared UI shell and navigation (`Layout.tsx`, `Sidebar.tsx`).
- `pages/`: Route views (`Dashboard`, `Hardware`, `VirtualMachines`, `Applications`, `Storage`, `NetworkShares`, `Networks`, `Map`, `Documents`, `Settings`, `Help`).
- `store/`: Zustand store (`useStore.ts`).
- `test/`: Vitest setup and unit/component tests (`useStore.test.ts`, `Sidebar.test.tsx`).
