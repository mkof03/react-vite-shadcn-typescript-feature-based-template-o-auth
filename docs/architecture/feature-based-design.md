# Feature-Based Design Philosophy

## Purpose

Organize application code around business features so developers and coding agents can find, understand, and change related behavior in one place. Apply this philosophy across projects while respecting the framework and existing project conventions.

Prefer clear ownership, practical boundaries, and simple implementations. Feature-based organization does not require CQRS, MediatR, a repository pattern, or a separate project for every feature.

## Core Principles

- Keep feature-specific code inside its owning feature.
- Keep genuinely shared code in clearly named shared locations.
- Use business-oriented feature names, such as Employees, Notifications, or ApplicationSettings.
- Keep related changes local to a feature wherever practical.
- Create folders when they contain useful code; do not create empty structures for consistency alone.
- Follow existing naming and casing conventions within each project.
- Keep each feature's README current as its implementation changes.

## Backend Organization

Backend features own contracts, DTOs, and services. Controllers, database contexts, scaffolded database models, and shared extensions remain outside feature folders.

```text
Backend/
  Controllers/
    ApplicationSettingsController.cs
    EmployeesController.cs
  Context/
    ApplicationDbContext.cs
  Models/
    ApplicationSetting.cs
    Employee.cs
  Extensions/
    IdentityExtensions.cs
  Features/
    ApplicationSettings/
      Contracts/
      DTOs/
      Services/
      README.md
    Employees/
      Contracts/
      DTOs/
      Services/
      README.md
```

The names in this example are illustrative. Use the project's existing names for its context and other infrastructure.

### Responsibilities

| Location | Responsibility |
| --- | --- |
| `Controllers/` | Centralized API controllers that handle HTTP concerns and delegate feature behavior to services. |
| `Context/` | Database context and its configuration, shared across features. |
| `Models/` | Database entity models, scaffolded from the database and shared across features. |
| `Extensions/` | Shared extension methods, including controller identity helpers. |
| `Features/<Feature>/Contracts/` | Feature service interfaces and other feature-owned abstractions. |
| `Features/<Feature>/DTOs/` | Feature-specific request, response, and data-transfer types. |
| `Features/<Feature>/Services/` | Feature business logic, orchestration, and feature-specific data access. |
| `Features/<Feature>/README.md` | Current documentation of the feature and its boundaries. |

### Backend Boundaries

- Keep controllers focused on routing, request handling, authorization, and HTTP responses. Place business behavior in feature services.
- Keep database entity models distinct from feature DTOs. Define API contracts deliberately rather than exposing scaffolded entities by default.
- Respect database-first workflows. Feature organization does not require switching to code-first migrations or changing the data-access technology.
- Avoid hand-editing scaffold-generated files for feature behavior. Use supported partial classes or separate configuration where appropriate.
- Keep feature-specific helpers with the feature. Place extensions in the shared `Extensions/` folder when they serve multiple features or controllers.
- When one feature needs another feature's behavior, use an explicit service contract rather than reaching into its implementation details.
- Keep shared infrastructure, such as authentication, database connections, and email transport, outside individual features in appropriate project-level locations.

## Frontend Organization

Frontend features own their API integration, UI, pages, types, and utilities.

```text
src/
  features/
    application-settings/
      api/
      components/
      pages/
      types/
      utils/
      README.md
    employees/
      api/
      components/
      pages/
      types/
      utils/
      README.md
  shared/
    components/
    ...
```

### Responsibilities

| Location | Responsibility |
| --- | --- |
| `api/` | Feature-specific API requests and integration with the shared API client. |
| `components/` | UI components owned by the feature. |
| `pages/` | Feature screens and route-level composition. |
| `types/` | Feature-specific types, including API request and response shapes. |
| `utils/` | Feature-specific utility functions. |
| `README.md` | Current documentation of the feature and its boundaries. |

### Frontend Boundaries

- Keep feature-specific code within its feature, including code used by several components of that same feature.
- Put reusable UI primitives, shared API infrastructure, and application-wide utilities in established shared locations.
- Promote code to shared locations when there is a clear shared responsibility; avoid speculative abstractions.
- Avoid importing another feature's internal components or utilities directly. Use an intentional public interface or extract genuinely shared behavior.
- Keep application bootstrapping, routing infrastructure, and application-wide providers in appropriate application-level locations.
- Add other feature-local folders, such as `hooks/`, only when the implementation needs them and project conventions support them.

## Feature README Expectations

Every feature has a `README.md` that describes its current implementation. Update it in the same change that alters documented behavior, contracts, dependencies, or structure.

Keep documentation concise and useful for future developers and coding agents. Include the following where applicable:

- **Purpose and scope:** What the feature does and what it owns.
- **Structure and entry points:** Key files, services, pages, and related centralized controllers.
- **Contracts:** API endpoints, service interfaces, and important request or response shapes.
- **Data and dependencies:** Relevant database models, tables, settings, shared infrastructure, and other features.
- **Behavior and rules:** Validation, authorization, defaults, and meaningful edge cases.
- **Verification:** Relevant tests and practical commands or steps to verify changes.
- **Known limitations:** Current constraints and operational considerations.

Document facts about the current code. Clearly label planned work, and remove stale guidance when the implementation changes. Do not include credentials or other secrets.

## Applying the Philosophy

For new functionality, identify the owning feature before placing files. Extend an existing feature when the responsibility belongs there; create a new feature when it represents a distinct business capability.

For refactoring, move related behavior together, update references, preserve existing behavior, and run relevant checks. Preserve unrelated changes and avoid expanding a structural refactor into an unrequested architectural rewrite.

Use this document as the reusable baseline. Record project-specific variations in the project's own guidance so developers and coding agents can apply them consistently.
