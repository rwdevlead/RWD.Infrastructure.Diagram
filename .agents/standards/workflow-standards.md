# Workflow Standards — RWD.Infrastructure.Diagram

This document establishes the mandatory workflow standards for AI agents and maintainers working directly on the **RWD.Infrastructure.Diagram** repository.

---

## 1. Core Workflow Principles

- **Read Before Writing:** Inspect existing architecture, models, API endpoints, or UI components before introducing changes.
- **Strict Scope Control:** Do not refactor code outside the defined scope of the instruction without explicit permission.
- **Verification First:** Validate code, syntax, builds, and test suites after completing modifications.

---

## 2. Session Lifecycle

Every AI session operating on this repository MUST follow this 5-step lifecycle:

```
┌─────────────┐     ┌─────────────┐     ┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│  1. Orient  │ ──> │  2. Plan    │ ──> │ 3. Execute  │ ──> │ 4. Verify   │ ──> │ 5. Hand Off │
└─────────────┘     └─────────────┘     └─────────────┘     └─────────────┘     └─────────────┘
```

### Step 1: Orient
- Read root [`AGENTS.md`](file:///Users/ka8kgj/Documents/Source/RWD.Infrastructure.Diagram/AGENTS.md).
- Read [`.agents/memory/PROJECT_CONTEXT.md`](file:///Users/ka8kgj/Documents/Source/RWD.Infrastructure.Diagram/.agents/memory/PROJECT_CONTEXT.md) for long-term project architecture and design decisions.
- Read [`.agents/memory/AI_HANDOFF.md`](file:///Users/ka8kgj/Documents/Source/RWD.Infrastructure.Diagram/.agents/memory/AI_HANDOFF.md) to understand recent work and active tasks.

### Step 2: Plan
- For non-trivial structural changes, outline the proposed files, schema, or workflow before writing code.
- Use [`.agents/templates/plan-template.md`](file:///Users/ka8kgj/Documents/Source/RWD.Infrastructure.Diagram/.agents/templates/plan-template.md) when presenting multi-step proposals to the user.
- If requirements are underspecified, clarify intent before making broad edits.
- **Questions vs. Directives:** Answer questions directly and propose action plans. Do not execute file edits on questions alone.

### Step 3: Execute
- Make direct, token-efficient, atomic edits.
- Maintain clean architecture boundaries (Core, Infrastructure, Api, Frontend).
- **Strict Scope Control:** Do not refactor code outside the defined scope of the instruction without explicit permission.

### Step 4: Verify
- Validate markdown syntax, skill YAML frontmatter headers, and path references.
- Run project build commands (`dotnet build RWD.Infrastructure.Diagram.sln`, `npm run build` in `src/Frontend`) or test commands.
- **Comment-Only Verification Exemption:** Running builds and unit tests is unnecessary if changes are strictly limited to writing code comments or documentation.

### Step 5: Hand Off
- Execute the `/handoff` skill to update [`.agents/memory/AI_HANDOFF.md`](file:///Users/ka8kgj/Documents/Source/RWD.Infrastructure.Diagram/.agents/memory/AI_HANDOFF.md).
- Record key architectural decisions or milestones in [`.agents/memory/PROJECT_CONTEXT.md`](file:///Users/ka8kgj/Documents/Source/RWD.Infrastructure.Diagram/.agents/memory/PROJECT_CONTEXT.md).

---

## 3. Workspace & File Hygiene

- **No Stray Files:** Place scratch scripts or temporary files in the designated scratch directory.
- **Clean Workspace:** Keep root directory clutter-free. Only canonical top-level files (`AGENTS.md`, `README.md`, `Makefile`, `Dockerfile`, `docker-compose.yml`) belong in the root.
