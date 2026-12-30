# OAuth 2.0 and OpenID Connect

Use this guide when creating a project from the template. It assumes a React application and an ASP.NET Core backend served from one HTTPS origin, with a single trusted OpenID Connect (OIDC) issuer per deployment.

**OAuth 2.0** lets an application obtain permission to call an API. **OpenID Connect** adds a signed ID token so the application can identify the user. This template uses OIDC for sign-in. It requests `openid profile` and does not retain provider tokens or request offline access. A provider that offers only OAuth needs a different integration.

## Set up a project

### 1. Register a web application

1. Create a separate **confidential web application** for each environment in the provider's console. Enable the authorization code flow with PKCE (S256). The provider must support OIDC discovery over HTTPS, a client secret sent to the token endpoint (`client_secret_post`), and the query response mode.
2. Register **`https://localhost:65291/signin-oidc`** for development. For production, register the exact public callback, for example `https://app.example.com/signin-oidc`. Match scheme, host, port, path and casing. Avoid wildcards. The backend receives this callback through the same public origin as React.
3. Copy the exact `issuer` from the provider's discovery document, including its path and any trailing slash. Use a tenant-specific issuer for a single-tenant project. Record the client ID and create a secret. The issuer is the authority URL, without the `/.well-known/openid-configuration` suffix.
4. Restrict which people can use this client at the provider and enable MFA as appropriate. **Any user accepted by the configured issuer for this client can access the sample dashboard and forecast.** Add application authorization before handling private data.

### 2. Configure local secrets

Install a patched .NET 10 SDK and Node.js 22.18+ or a newer supported LTS. Use the HTTPS launch profile. In a new copy, replace `UserSecretsId` in the server project file with a new GUID first. Projects sharing that ID share the same local secrets.

Run from the repository root in PowerShell.

```powershell
dotnet dev-certs https --trust
Set-Location react-vite-shadcn-typescript-template.client
npm ci
Set-Location ../react-vite-shadcn-typescript-template.Server
dotnet user-secrets set "Authentication:Oidc:Authority" "https://identity.example.com/tenant"
dotnet user-secrets set "Authentication:Oidc:ClientId" "replace-with-client-id"
$secret = Read-Host "OIDC client secret" -MaskInput
@{ "Authentication:Oidc:ClientSecret" = $secret } | ConvertTo-Json | dotnet user-secrets set
Remove-Variable secret
dotnet run --launch-profile https
```

`-MaskInput` requires PowerShell 7.1 or later. Alternatively, use **Manage User Secrets** on the server project in Visual Studio. [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets?view=aspnetcore-10.0) stores development values outside the repository in plaintext. Keep production credentials in a managed secret store. Never put secrets in `appsettings*.json`, `VITE_*`, React code, source control, logs or screenshots.

Open [the backend root](https://localhost:7176/) to start the SPA proxy, then use [the Vite origin](https://localhost:65291/). If running the two processes separately, start `npm run dev` in the client and open the Vite origin. Vite uses the ASP.NET development certificate and forwards `/api/`, `/signin-oidc` and `/weatherforecast` to Kestrel over verified HTTPS. Add any future API prefixes to the proxy or put routes under `/api/`.

In Development, leaving all three provider settings empty shows setup instructions and keeps protected routes locked. Partial configuration and invalid URLs stop startup. Restart after changing settings.

### 3. Configure each deployment

The server reads these environment variables or the equivalent colon-separated .NET configuration keys.

| Variable | Example or source |
| --- | --- |
| `Authentication__Oidc__Authority` | Exact issuer, e.g. `https://identity.example.com/tenant` |
| `Authentication__Oidc__ClientId` | Client ID for this deployment |
| `Authentication__Oidc__ClientSecret` | Inject a rotated secret from the secret store |
| `Authentication__Oidc__PublicOrigin` | `https://app.example.com`, without a path. Development defaults to `https://localhost:65291` |
| `AllowedHosts` | `app.example.com` without a port. Defaults to `localhost` |

Run `dotnet publish react-vite-shadcn-typescript-template.Server -c Release` from the root. This builds React and includes it in the server's published `wwwroot`. Serve the app at the root of the configured HTTPS origin. Production requires all four OIDC settings and applies HSTS and a Content Security Policy.

- Use separate origins, registrations and Data Protection keys for separate projects and environments. Cookies are scoped by hostname, **not by port**. Multiple localhost projects can overwrite each other's cookies. Use distinct local hostnames or unique cookie names when running them together.
- Persist and encrypt the [Data Protection key ring](https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-10.0). Replicas of the same deployment need shared keys and the same application name to read cookies and OIDC state. Retain old keys during rotation.
- If terminating TLS upstream, configure [forwarded headers](https://learn.microsoft.com/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0) for **known proxies only** before HTTPS redirection and authentication. Preserve the public host and scheme. Keep the API same-origin and avoid credentialed cross-origin access.
- Exclude callback queries, request bodies, headers containing credentials, cookies and redirects from proxy and telemetry logs. Never cache session, callback or user-specific responses at a shared edge. Rate-limit login initiation at the ingress and monitor failures without recording credentials.
- Review scripts and dependencies. An HttpOnly cookie limits direct access to the cookie, but malicious same-origin JavaScript can still act as the user. Keep the production CSP narrow. Static files are public, including bundled sample data.

## How a session works

1. React requests `GET /api/auth/session`. The server returns a non-cacheable snapshot containing `configured`, `user` (null or a display name object), `expiresInSeconds` and a CSRF request token. A separate Secure, HttpOnly antiforgery cookie accompanies the token.
2. **Sign in** submits a browser form to `POST /api/auth/login` with `__RequestVerificationToken`. The server checks CSRF and initiates OIDC. The middleware binds the challenge to the browser with protected state, correlation and nonce cookies. PKCE binds code redemption to the client's verifier.
3. The provider authenticates the user and returns a short-lived code to `/signin-oidc`. ASP.NET Core exchanges it server-side and checks the ID token signature, issuer, audience, lifetime and nonce. On success it redirects to `/`. Callback failures return a generic error. No user-supplied return URL is followed.
4. The browser sends a protected `__Host-app.session` cookie with subsequent requests. It is Secure, HttpOnly, SameSite=Lax, host-only and scoped to `/`. The ticket contains the issuer, subject, client ID and optional display name. The lifetime is one hour without sliding renewal. React keeps the display name and CSRF token in memory. It refreshes on focus, page restoration, expiry and HTTP 401.
5. **Sign out** calls `POST /api/auth/logout` with the CSRF header and clears the local cookie. The provider may still have an SSO session. Signing in again may skip the password prompt. Clearing a browser cookie cannot invalidate a previously copied ticket. Projects requiring immediate revocation or account-disable enforcement should add server-side ticket storage or session validation. Provider-wide logout requires separate provider configuration.

## Reuse in application code

The server's fallback policy requires authentication by default. Use `[AllowAnonymous]` deliberately. Use policy and resource checks for roles, tenant membership and record ownership. Use the validated [issuer and subject pair](https://openid.net/specs/openid-connect-core-1_0.html#ClaimStability) as the external identity. Names and email addresses can change. The template intentionally drops provider roles and other claims. Map only trusted, necessary claims or consult application permissions on the server.

The global MVC antiforgery filter checks unsafe controller requests. Keep GET and HEAD read-only. Minimal API endpoints need their own antiforgery enforcement. The OIDC middleware handles its callback outside MVC using protocol-specific checks.

Inside `<AuthProvider>`, use the public hook in a component.

```tsx
import { useAuth } from "@/features/auth"

export function ForecastButton() {
  const { apiFetch } = useAuth()

  async function loadForecast() {
    const response = await apiFetch("/weatherforecast")
    if (!response.ok) return
    const forecasts = await response.json()
    // Render forecasts in component state.
  }

  return <button onClick={loadForecast}>Load forecast</button>
}
```

`apiFetch` enforces same-origin requests, rejects redirects, and adds `X-CSRF-TOKEN` for writes. It returns the original response without retrying a mutation. Handle 400 (including stale CSRF tokens), 401 (missing session) and 403 (insufficient permission) appropriately. Reload to refresh stale forms after an account change. The React gate is for presentation. Enforce permissions on every server operation.

If a project needs delegated access to another API, design a least-privilege server-side token store and renewal policy. Do not put access or refresh tokens into the browser, session JSON or cookie ticket.

## Verify and troubleshoot

- From the repository root run `dotnet test Server.Tests`. Tests use a local simulated provider with real middleware and require no credentials. In the client directory run `npm test`, `npm run lint`, `npm run build` and `npm audit`.
- In a private browser window, confirm `/weatherforecast` returns 401. Sign in and confirm it returns five items. Reload, sign out in the sidebar and confirm the endpoint returns 401 again. Cancel sign-in once to check error handling. An unprotected login POST should return 400.
- For a redirect mismatch, compare the exact registered URI with the public origin plus `/signin-oidc`. For a correlation or nonce failure check cookies, TLS, shared keys and proxy forwarding. For a successful provider login followed by an error, compare the issuer exactly and check the client registration, credential lifetime and server clock.
- If the Vite origin cannot reach the server, check the trusted development certificate and ports 65291 and 7176. Use the Kestrel HTTPS profile. Changing ports requires updating the server SPA URL, Vite configuration, public origin and provider registration together.

## Standards and implementation references

- [IETF RFC 9700, OAuth 2.0 Security Best Current Practice](https://www.rfc-editor.org/rfc/rfc9700.html)
- [Microsoft's ASP.NET Core OIDC guidance](https://learn.microsoft.com/aspnet/core/security/authentication/configure-oidc-web-authentication?view=aspnetcore-10.0)
- [ASP.NET Core antiforgery guidance](https://learn.microsoft.com/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0)
