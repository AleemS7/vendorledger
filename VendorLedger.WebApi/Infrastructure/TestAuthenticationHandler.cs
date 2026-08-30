using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace VendorLedger.WebApi.Infrastructure;

/// <summary>
/// Header-based authentication for Development ONLY, so the API is exercisable before
/// Entra External ID exists: send <c>Authorization: Test &lt;username&gt;</c>.
/// Without that header it returns NoResult, so unauthenticated requests still get 401
/// even in Development. Registration happens only when the environment is Development,
/// and a startup guard in Program.cs fails fast if the scheme ever exists elsewhere —
/// this handler must never be reachable in production (threat model).
/// </summary>
public sealed class TestAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Test";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (!header.StartsWith(SchemeName + " ", StringComparison.Ordinal))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var userName = header[(SchemeName.Length + 1)..].Trim();
        if (userName.Length == 0)
        {
            return Task.FromResult(AuthenticateResult.Fail("Missing test user name."));
        }

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, userName)], SchemeName);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
