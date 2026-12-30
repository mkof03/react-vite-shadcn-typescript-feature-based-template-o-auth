# Backend Feature Template

Copy the `_TEMPLATE` folder into `Features/` and rename the copy using a business-oriented PascalCase name, such as `Employees` or `ApplicationSettings`.

| Folder | Responsibility |
| --- | --- |
| `Contracts/` | Service interfaces and feature-owned abstractions. |
| `DTOs/` | Feature-specific request and response types. |
| `Services/` | Business logic, orchestration, and feature-specific data access. |

Remove directories the copied feature does not need, and remove `.gitkeep` files as real files are added. Keep HTTP controllers in the server's centralized `Controllers/` directory. Register the feature service in `Program.cs` when implementing it. Keep shared database contexts, scaffolded models, and extensions in their project-level locations.

## Feature README

Replace this document with the feature's own README. Describe the purpose, entry points, contracts, dependencies, behavior, verification steps, and any known limitations.

See the [Feature-Based Design guide](../../../docs/architecture/feature-based-design.md) for the full conventions and the [weather forecast](../WeatherForecast/README.md) for an implemented example.
