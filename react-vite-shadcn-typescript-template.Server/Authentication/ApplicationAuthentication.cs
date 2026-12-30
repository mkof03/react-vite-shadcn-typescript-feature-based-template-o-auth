using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace react_vite_shadcn_typescript_template.Server.Authentication;

internal static class ApplicationAuthentication
{
    public static void AddApplicationAuthentication(this WebApplicationBuilder builder)
    {
        var settings = OidcSettings.Load(builder.Configuration, builder.Environment.IsDevelopment());
        builder.Services.AddSingleton(settings);
        builder.Services.AddAuthorization(options =>
            options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        builder.Services.AddAntiforgery(options =>
        {
            options.HeaderName = "X-CSRF-TOKEN";
            options.Cookie.Name = "__Host-app.csrf";
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.HttpOnly = true;
            options.Cookie.Path = "/";
        });

        var authentication = builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "__Host-app.session";
                options.Cookie.Path = "/";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.ExpireTimeSpan = TimeSpan.FromHours(1);
                options.SlidingExpiration = false;
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
                options.Events.OnValidatePrincipal = context =>
                {
                    // Invalidate old sessions if the application changes provider or registration.
                    if (!settings.IsConfigured || context.Principal?.FindFirstValue("iss") != settings.Authority
                        || context.Principal.FindFirstValue("aud") != settings.ClientId)
                    {
                        context.RejectPrincipal();
                    }
                    return Task.CompletedTask;
                };
            });

        if (settings.IsConfigured)
        {
            authentication.AddOpenIdConnect(options => ConfigureProvider(options, settings));
        }
    }

    private static void ConfigureProvider(OpenIdConnectOptions options, OidcSettings settings)
    {
        options.Authority = settings.Authority;
        options.ClientId = settings.ClientId;
        options.ClientSecret = settings.ClientSecret;
        options.RequireHttpsMetadata = true;
        options.ResponseType = OpenIdConnectResponseType.Code;
        options.ResponseMode = OpenIdConnectResponseMode.Query;
        options.UsePkce = true;
        options.SaveTokens = false;
        options.MapInboundClaims = false;
        options.ClaimActions.Clear(); // Keep the explicitly selected issuer and audience below.
        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.CallbackPath = "/signin-oidc";
        // Sign-out is local and requires an antiforgery-protected POST.
        options.RemoteSignOutPath = PathString.Empty;
        options.SignedOutCallbackPath = PathString.Empty;
        options.Events.OnRedirectToIdentityProvider = context =>
        {
            // Never take the OAuth redirect URI from an incoming Host header.
            context.ProtocolMessage.RedirectUri = settings.PublicOrigin.TrimEnd('/') + options.CallbackPath.Value;
            return Task.CompletedTask;
        };
        options.Events.OnTokenValidated = context =>
        {
            var principal = context.Principal!;
            var subject = principal.FindFirstValue("sub");
            if (string.IsNullOrWhiteSpace(subject) || context.SecurityToken.Issuer != settings.Authority)
            {
                context.Fail("Invalid identity.");
                return Task.CompletedTask;
            }

            // Only persist the stable identity, registration and display name.
            var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme, "name", "role");
            identity.AddClaim(new Claim("iss", settings.Authority));
            identity.AddClaim(new Claim("sub", subject));
            identity.AddClaim(new Claim("aud", settings.ClientId));
            if (principal.FindFirstValue("name") is { Length: > 0 and <= 200 } name)
            {
                identity.AddClaim(new Claim("name", name));
            }
            context.Principal = new ClaimsPrincipal(identity);
            return Task.CompletedTask;
        };
        options.Events.OnRemoteFailure = context =>
        {
            context.HandleResponse();
            context.Response.Redirect("/?authError=1");
            return Task.CompletedTask;
        };
    }
}
