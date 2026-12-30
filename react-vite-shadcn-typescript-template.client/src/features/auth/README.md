# Authentication

`index.ts` exports `AuthProvider` and `useAuth`. The provider wraps the dashboard in `src/App.tsx`. It checks the cookie session through `api/session.ts` and renders `components/session-screen.tsx` during loading, setup, errors or sign-in. The sidebar uses the display name and local sign-out action. The hook exposes `user`, `signOut` and `apiFetch` to authenticated children.

The server owns identity validation and authorization. No provider credentials or tokens belong in the client. See [OAuth setup](../../../../docs/oauth.md) for endpoints, CSRF handling, session lifetime, limitations and provider configuration.

Run `npm test`, `npm run lint` and `npm run build` in the client directory. Verify sign-in and sign-out with the configured provider using the guide.
