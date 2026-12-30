namespace react_vite_shadcn_typescript_template.Server.Authentication;

public sealed class OidcSettings
{
    public string Authority { get; init; } = "";
    public string PublicOrigin { get; init; } = "";
    public string ClientId { get; init; } = "";
    public string ClientSecret { get; init; } = "";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ClientId);

    public static OidcSettings Load(IConfiguration configuration, bool development)
    {
        var settings = configuration.GetSection("Authentication:Oidc").Get<OidcSettings>() ?? new();
        if (development && !settings.IsConfigured && string.IsNullOrWhiteSpace(settings.Authority)
            && string.IsNullOrWhiteSpace(settings.ClientSecret))
        {
            return settings; // Development setup screen only. Protected endpoints still require a session.
        }

        if (!settings.IsConfigured || string.IsNullOrWhiteSpace(settings.ClientSecret)
            || !IsHttpsUrl(settings.Authority) || !IsHttpsUrl(settings.PublicOrigin)
            || new Uri(settings.PublicOrigin).AbsolutePath != "/")
        {
            throw new InvalidOperationException(
                "Configure Authentication:Oidc with an HTTPS Authority, HTTPS PublicOrigin (origin only), ClientId and ClientSecret. See docs/oauth.md.");
        }

        return settings;
    }

    private static bool IsHttpsUrl(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
        && uri.UserInfo == "" && uri.Query == "" && uri.Fragment == "";
}
