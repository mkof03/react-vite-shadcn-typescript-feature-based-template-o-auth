# Frontend Feature Template

Copy the `_TEMPLATE` folder into `src/features/` and rename the copy using a business-oriented, lowercase kebab-case name, such as `employees` or `application-settings`.

| Folder | Responsibility |
| --- | --- |
| `api/` | Feature-specific API calls and integration with shared API infrastructure. |
| `components/` | Feature-owned UI components. |
| `hooks/` | Feature-specific React hooks and reusable stateful logic. |
| `pages/` | Feature screens and route-level composition. |
| `types/` | Feature-specific types and API contracts. |
| `utils/` | Feature-specific helper functions. |

Remove directories the copied feature does not need, and remove `.gitkeep` files as real files are added. Keep application-wide UI, hooks, and utilities in `src/shared/`. Add the page to application routing and navigation when needed.

## Feature README

Replace this document with the feature's own README. Describe the purpose, entry points, contracts, dependencies, behavior, verification steps, and any known limitations.

See the [Feature-Based Design guide](../../../../docs/architecture/feature-based-design.md) for the full conventions and the [dashboard](../dashboard/README.md) for an implemented example.
