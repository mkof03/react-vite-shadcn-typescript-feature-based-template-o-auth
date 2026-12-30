# React + Vite + shadcn/ui + ASP.NET Core

A starter template for building TypeScript frontends and ASP.NET Core APIs using a feature-based architecture.

## Sign in and run locally

Start with the [OAuth and OpenID Connect setup guide](docs/oauth.md). The template uses .NET 10 LTS, React and a confidential web client. ASP.NET Core handles the provider exchange and protects API endpoints by default. Development shows setup instructions until you configure a provider. Other environments require complete settings to start.

## Project structure

| Location | Purpose |
| --- | --- |
| [`react-vite-shadcn-typescript-template.client/`](react-vite-shadcn-typescript-template.client/) | React, TypeScript, Vite, and shadcn/ui frontend |
| [`react-vite-shadcn-typescript-template.Server/`](react-vite-shadcn-typescript-template.Server/) | ASP.NET Core backend |
| [`docs/`](docs/) | Reusable architecture, design, and technology guides |

### Feature organization

The frontend groups business code in `src/features/`. Application layout lives in `src/app/`, and reusable shadcn components, hooks, and utilities live in `src/shared/`. The shadcn configuration resolves to these shared locations.

The backend groups service contracts, DTOs, and implementations in `Features/`. Controllers remain in the centralized `Controllers/` folder and delegate feature behavior to registered services.

Copy the appropriate `_TEMPLATE` directory when creating a feature, rename it, and retain the folders needed for the implementation.

- [Frontend feature template](react-vite-shadcn-typescript-template.client/src/features/_TEMPLATE/README.md)
- [Backend feature template](react-vite-shadcn-typescript-template.Server/Features/_TEMPLATE/README.md)

Use the existing examples for reference:

- [Dashboard frontend](react-vite-shadcn-typescript-template.client/src/features/dashboard/README.md)
- [Authentication frontend](react-vite-shadcn-typescript-template.client/src/features/auth/README.md)
- [Weather Forecast backend](react-vite-shadcn-typescript-template.Server/Features/WeatherForecast/README.md)

## Development guides

Start with the feature-based architecture guide when adding or organizing application code. Use the design guide and relevant technology guides for implementation details.

### Architecture and design

- [Feature-Based Design](docs/architecture/feature-based-design.md) — feature ownership, frontend and backend structure, and feature README conventions.
- [Design Guide](docs/design.md) — inclusive product design, accessibility, layout, interaction, and visual consistency.

### Frontend

- [React with Vite](docs/frontend/react-vite.md) — frontend framework and build tooling.
- [shadcn/ui](docs/frontend/shadcn.md) — component selection, composition, and working with the shadcn MCP server.

### Backend

- [ASP.NET Core](docs/backend/aspnet.md) — backend framework and application foundations.
- [Entity Framework Core](docs/backend/entity-framework.md) — database-first schema design, SQL scripts, and scaffolding.
- [Serilog](docs/backend/serilog.md) — structured logging and configuration.

The guides describe reusable project conventions and recommended workflows. Refer to the current application code for the setup and capabilities already implemented in this template.
