# Dashboard

The dashboard is the example frontend feature in this template. It displays summary cards, a visitor chart, and an interactive document table.

## Structure

- `pages/dashboard-page.tsx` — page composition rendered by `src/App.tsx`.
- `components/section-cards.tsx` — summary metrics.
- `components/chart-area-interactive.tsx` — visitor chart and time range controls.
- `components/data-table.tsx` — document table, sorting, pagination, row selection, reordering, and editing controls.
- `types/dashboard-row.ts` — document row shape.
- `data/data.json` — local sample document records.

The page uses shared shadcn/ui components and the shared mobile hook. Application navigation and layout are owned by `src/app/layout/`.

The dashboard uses sample data and local UI state. It has no backend API integration or persistent storage. Add feature-local `api/` and `utils/` folders when the feature needs them.

## Verification

Run `npm run build` and `npm run lint` from the client project. Follow the [sign-in setup](../../../../docs/oauth.md) to open the dashboard and exercise the chart, table, and sidebar.
