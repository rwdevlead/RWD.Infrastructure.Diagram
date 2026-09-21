# Coding Standards — RWD.Infrastructure.Diagram

This document defines the mandatory code and content standards for maintainers and AI agents working on the **RWD.Infrastructure.Diagram** repository.

---

## 1. General Principles

- **Tool Portability:** All standards, skills, templates, and documentation must remain strictly agent-agnostic. Avoid vendor-specific syntax or features tied exclusively to a single AI tool.
- **GitHub Flavored Markdown (GFM):** Use standard Markdown syntax, clear heading hierarchies (`#`, `##`, `###`), and GitHub-style callouts (`> [!NOTE]`, `> [!TIP]`, `> [!IMPORTANT]`) where emphasis is needed.
- **Clickable File Links:** Always format internal repository file paths as markdown links using the `file://` URI scheme (e.g. [`AGENTS.md`](file:///Users/ka8kgj/Documents/Source/RWD.Infrastructure.Diagram/AGENTS.md)).

---

## 2. Architecture & Code Patterns

- **Clean Architecture Boundaries:**
  - `Core`: Plain C# domain entities, enums, value objects, and repository interfaces. No external database or framework dependencies.
  - `Infrastructure`: EF Core `AppDbContext`, migrations, and concrete repository implementations.
  - `Api`: Minimal API route mappings, static file hosting, DTOs, and middleware.
  - `Frontend`: React (Vite) client, Zustand store for global client state, Vanilla CSS styling.
- **Repository Pattern:** Minimal API route endpoints should interact through abstractions (`IRepository`, `IUnitOfWork`) rather than direct database context manipulations where applicable.
- **No CQRS / Microservices:** Keep design simple, modular, and single-container.

---

## 3. Skill & Template Authoring Rules

- **Valid YAML Frontmatter:** Every `SKILL.md` MUST include valid YAML frontmatter at the top:
  ```yaml
  ---
  name: skill-name
  description: Clear, concise trigger description.
  argument-hint: "[optional arguments]"
  ---
  ```
- **Template Placeholder Conventions:** Standardize variable substitutions using Mustache syntax:
  - `{{PROJECT_NAME}}`: Name of target repository or project.
  - `{{PROJECT_DESCRIPTION}}`: Concise summary of target project purpose.
  - `{{TECH_STACK}}`: Core programming languages, frameworks, and tooling.
  - `{{DATE}}` & `{{AUTHOR}}`: Metadata placeholders for templates.

---

## 4. Token Efficiency & Instruction Density

- **Concise & Direct:** Keep instructions bulleted, scannable, and actionable.
- **High Signal-to-Noise Ratio:** Eliminate conversational filler, redundant introductions, and repetitive disclaimers.
- **Self-Contained Guidance:** Ensure standards and skills contain enough context for AI agents to execute tasks without multi-turn clarification.

---

## 5. Verification & Quality Assurance

- **Syntax & Link Verification:** Validate frontmatter, link paths, and markdown rendering before finishing work.
- **Clean Repo Policy:** Never leave scratch scripts or un-tracked temporary files outside of scratch directories.
- **Build Verification:** Verify C# builds (`dotnet build`) and frontend builds (`npm run build`) succeed when code is modified.
