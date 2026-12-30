using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using react_vite_shadcn_typescript_template.Server.Authentication;

namespace react_vite_shadcn_typescript_template.Server.Controllers;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController(IAntiforgery antiforgery, OidcSettings settings) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("session")]
    public async Task<IActionResult> Session()
    {
        var ticket = await HttpContext.AuthenticateAsync();
        return Ok(new
        {
            configured = settings.IsConfigured,
            csrfToken = antiforgery.GetAndStoreTokens(HttpContext).RequestToken,
            user = ticket.Succeeded ? new { name = User.Identity?.Name ?? "Signed in" } : null,
            expiresInSeconds = (ticket.Properties?.ExpiresUtc - DateTimeOffset.UtcNow)?.TotalSeconds
        });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login()
    {
        if (!settings.IsConfigured)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }

        return Challenge(new AuthenticationProperties { RedirectUri = "/" },
            OpenIdConnectDefaults.AuthenticationScheme);
    }

    [HttpPost("logout")]
    public IActionResult Logout() => SignOut(CookieAuthenticationDefaults.AuthenticationScheme);
}
