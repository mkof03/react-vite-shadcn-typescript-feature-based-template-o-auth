# shadcn/ui

## Purpose

Use shadcn/ui as the starting point for frontend UI components. Prioritize existing components and composition over building bespoke controls for common interactions.

shadcn/ui provides component source code that becomes part of the application, allowing the team to adapt it to project requirements while maintaining a consistent UI foundation.

## Component Selection

Follow this order when building UI:

1. Reuse the project's existing shadcn/ui components and established patterns.
2. Use the shadcn MCP server to find suitable components, blocks, and usage examples when something is missing.
3. Compose and style those components to meet the feature's requirements.
4. Build a bespoke component when existing components and composition cannot reasonably meet the need.

For example, use the existing dialog, button, input, and select components to build a feature-specific settings dialog. The settings dialog is custom application UI; its underlying controls should reuse the shared foundation.

## Why Prioritize It?

- **Consistency:** Shared controls provide predictable appearance and interactions across features.
- **Less duplicated work:** Teams can focus on application behavior rather than repeatedly implementing common controls.
- **Ownership:** Component source is available locally and can be adapted when requirements change.
- **Composition:** Smaller components can be combined into feature-specific interfaces.
- **Maintainability:** Shared fixes and styling improvements can benefit multiple features.

## Work with the shadcn MCP Server

Configure the official shadcn MCP server in the AI agent's environment and use it when discovering, adding, or extending shadcn/ui components. It connects the agent to component registries and supports finding components, inspecting examples, and obtaining installation commands.

The agent should:

- Inspect existing components and the project's shadcn configuration before adding anything.
- Consult the MCP server for current component APIs and composition patterns instead of guessing from memory.
- Prefer the official registry and the project's explicitly configured registries.
- Add only the components needed, following the project's existing paths, aliases, styling, and package manager.
- Review installation changes before replacing locally customized components.
- If the MCP server is unavailable, explain that limitation and use the official documentation and existing local components as a fallback.

See the [official MCP setup documentation](https://ui.shadcn.com/docs/mcp) for agent-specific configuration.

## Project Boundaries

- Keep shared UI primitives in the project's shared UI location, following its configured component aliases.
- Keep feature-specific compositions inside the owning feature's `components/` folder.
- Use the project's theme tokens and component variants rather than introducing inconsistent one-off styles.
- Preserve keyboard interaction, focus behavior, semantic structure, and accessible labels when composing or customizing components. Verify accessibility in the finished UI.
- Before changing a shared component, consider every feature that uses it. Prefer a feature-local composition or an appropriate variant when the change serves a specific use case.

## References

- [shadcn/ui introduction](https://ui.shadcn.com/docs)
- [shadcn MCP server](https://ui.shadcn.com/docs/mcp)
