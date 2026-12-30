using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using react_vite_shadcn_typescript_template.Server.Authentication;
using Xunit;

public sealed class AuthenticationTests : IDisposable
{
    private const string Authority = "https://identity.example";
    private const string AppOrigin = "https://localhost:65291";
    private readonly TestProvider provider = new();
    private readonly WebApplicationFactory<Program> factory;
    private readonly HttpClient client;

    public AuthenticationTests()
    {
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureLogging(logging => logging.ClearProviders());
            builder.ConfigureServices(services => services.AddDataProtection().UseEphemeralDataProtectionProvider());
            builder.UseSetting("Authentication:Oidc:Authority", Authority);
            builder.UseSetting("Authentication:Oidc:PublicOrigin", AppOrigin);
            builder.UseSetting("Authentication:Oidc:ClientId", "test-client");
            builder.UseSetting("Authentication:Oidc:ClientSecret", "test-secret");
            builder.ConfigureServices(services =>
                services.Configure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, options =>
                {
                    options.Configuration = new OpenIdConnectConfiguration
                    {
                        Issuer = Authority,
                        AuthorizationEndpoint = Authority + "/authorize",
                        TokenEndpoint = Authority + "/token",
                        SigningKeys = { provider.SigningKey }
                    };
                    options.BackchannelHttpHandler = provider;
                }));
        });
        client = factory.CreateClient(new() { BaseAddress = new Uri(AppOrigin), AllowAutoRedirect = false });
    }

    [Fact]
    public async Task AnonymousRequestsFailClosed()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/weatherforecast")).StatusCode);
        var session = await Session();
        Assert.True(session.GetProperty("configured").GetBoolean());
        Assert.Equal(JsonValueKind.Null, session.GetProperty("user").ValueKind);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync("/api/auth/login", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync("/api/auth/logout", null)).StatusCode);
    }

    [Fact]
    public async Task CodeFlowEstablishesLimitedSessionAndLogoutRequiresCsrf()
    {
        var callback = await BeginLogin();
        var response = await client.GetAsync(callback);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/", response.Headers.Location?.OriginalString);
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("__Host-app.session="));
        foreach (var attribute in new[] { "secure", "httponly", "samesite=lax", "path=/" })
            Assert.Contains(attribute, cookie, StringComparison.OrdinalIgnoreCase);

        var options = factory.Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(CookieAuthenticationDefaults.AuthenticationScheme);
        var ticket = options.TicketDataFormat.Unprotect(cookie.Split(';')[0].Split('=', 2)[1]);
        Assert.NotNull(ticket);
        Assert.Empty(ticket.Properties.GetTokens());
        Assert.Equal(new[] { "aud", "iss", "name", "sub" }, ticket.Principal.Claims.Select(c => c.Type).Order());

        var session = await Session();
        Assert.Equal("Ada", session.GetProperty("user").GetProperty("name").GetString());
        Assert.DoesNotContain("private", session.GetRawText());
        Assert.DoesNotContain("test-secret", session.GetRawText());
        Assert.InRange(session.GetProperty("expiresInSeconds").GetDouble(), 3540, 3600);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/weatherforecast")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync("/api/auth/logout", null)).StatusCode);
        client.DefaultRequestHeaders.Add("X-CSRF-TOKEN", session.GetProperty("csrfToken").GetString());
        Assert.True((await client.PostAsync("/api/auth/logout", null)).IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/weatherforecast")).StatusCode);
    }

    [Fact]
    public async Task CancelledLoginReturnsOnlyGenericError()
    {
        var callback = await BeginLogin();
        var response = await client.GetAsync(callback.Replace("code=test-code", "error=access_denied&error_description=private"));
        Assert.Equal("/?authError=1", response.Headers.Location?.OriginalString);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/weatherforecast")).StatusCode);
    }

    [Theory]
    [InlineData("state")]
    [InlineData("nonce")]
    [InlineData("audience")]
    [InlineData("issuer")]
    public async Task InvalidCallbacksCannotCreateASession(string invalid)
    {
        var callback = await BeginLogin();
        provider.Invalid = invalid;
        var response = await client.GetAsync(invalid == "state" ? "/signin-oidc?code=invalid&state=invalid" : callback);
        Assert.Equal("/?authError=1", response.Headers.Location?.OriginalString);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/weatherforecast")).StatusCode);
    }

    private async Task<JsonElement> Session()
    {
        var response = await client.GetAsync("/api/auth/session");
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl?.NoStore);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<string> BeginLogin()
    {
        var session = await Session();
        var form = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = session.GetProperty("csrfToken").GetString()!
        };
        var response = await client.PostAsync("/api/auth/login?returnUrl=https://other.example", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = response.Headers.Location!;
        Assert.StartsWith(Authority + "/authorize?", location.AbsoluteUri);
        var query = QueryHelpers.ParseQuery(location.Query);
        Assert.Equal("code", query["response_type"]);
        Assert.Equal("S256", query["code_challenge_method"]);
        Assert.Equal(AppOrigin + "/signin-oidc", query["redirect_uri"]);
        Assert.False(query.ContainsKey("client_secret"));
        provider.Challenge = query["code_challenge"].ToString();
        provider.Nonce = query["nonce"].ToString();
        return QueryHelpers.AddQueryString("/signin-oidc?code=test-code", "state", query["state"].ToString());
    }

    // Only replace the external provider. Cookies, antiforgery, PKCE and ID token validation run normally.
    private sealed class TestProvider : HttpMessageHandler
    {
        private readonly RSA rsa = RSA.Create(2048);
        public RsaSecurityKey SigningKey => new(rsa) { KeyId = "test-key" };
        public string Challenge { get; set; } = "";
        public string Nonce { get; set; } = "";
        public string Invalid { get; set; } = "";

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Assert.Equal(Authority + "/token", request.RequestUri?.AbsoluteUri);
            var form = QueryHelpers.ParseQuery(await request.Content!.ReadAsStringAsync(token));
            Assert.Equal("test-secret", form["client_secret"]);
            Assert.Equal("test-code", form["code"]);
            Assert.Equal(AppOrigin + "/signin-oidc", form["redirect_uri"]);
            var verifier = Encoding.ASCII.GetBytes(form["code_verifier"].ToString());
            Assert.Equal(Challenge, Base64UrlEncoder.Encode(SHA256.HashData(verifier)));

            var idToken = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Issuer = Invalid == "issuer" ? "https://other.example" : Authority,
                Audience = Invalid == "audience" ? "other" : "test-client",
                SigningCredentials = new SigningCredentials(SigningKey, SecurityAlgorithms.RsaSha256),
                Claims = new Dictionary<string, object>
                {
                    ["sub"] = "private-id", ["name"] = "Ada", ["nonce"] = Invalid == "nonce" ? "other" : Nonce
                }
            });
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new { id_token = idToken, access_token = "private-token", token_type = "Bearer" })
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) rsa.Dispose();
            base.Dispose(disposing);
        }
    }

    public void Dispose()
    {
        client.Dispose();
        factory.Dispose();
        provider.Dispose();
    }
}

public sealed class OidcSettingsTests
{
    [Theory]
    [InlineData("http://identity.example", "https://localhost:65291")]
    [InlineData("https://identity.example", "https://localhost:65291/path")]
    [InlineData("", "https://localhost:65291")]
    public void InvalidSettingsPreventStartup(string authority, string origin)
    {
        var config = new ConfigurationManager
        {
            ["Authentication:Oidc:Authority"] = authority,
            ["Authentication:Oidc:ClientId"] = "test-client",
            ["Authentication:Oidc:ClientSecret"] = "test-secret",
            ["Authentication:Oidc:PublicOrigin"] = origin
        };
        Assert.Throws<InvalidOperationException>(() => OidcSettings.Load(config, development: true));
    }

    [Fact]
    public void OnlyDevelopmentAcceptsEmptySettings()
    {
        Assert.Throws<InvalidOperationException>(() => OidcSettings.Load(new ConfigurationManager(), development: false));
        Assert.False(OidcSettings.Load(new ConfigurationManager(), development: true).IsConfigured);
    }
}
