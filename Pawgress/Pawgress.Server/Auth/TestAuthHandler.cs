using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace Pawgress.Server.Auth;

public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock)
        : base(options, logger, encoder, clock)
    {
    }

protected override Task<AuthenticateResult> HandleAuthenticateAsync()
{
    var authHeader = Request.Headers["Authorization"].ToString();

    if (string.IsNullOrEmpty(authHeader))
    {
        return Task.FromResult(AuthenticateResult.Fail("No Authorization header"));
    }

    // Expect: "Bearer <token>"
    if (!authHeader.StartsWith("Bearer "))
    {
        return Task.FromResult(AuthenticateResult.Fail("Invalid scheme"));
    }

    var token = authHeader.Substring("Bearer ".Length);

    // ❌ invalid token
    if (token == "invalid-token")
    {
        return Task.FromResult(AuthenticateResult.Fail("Invalid token"));
    }

    // ⚠️ no user claims
    if (token == "no-user")
    {
        var identity = new ClaimsIdentity(); // no claims
        var principal = new ClaimsPrincipal(identity);

        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(principal, "Test")));
    }

    // ✅ valid token
    if (token == "test-token" || token == "test")
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "test-user-id")
        };

        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(principal, "Test")));
    }

    // ❌ everything else → unauthorized
    return Task.FromResult(AuthenticateResult.Fail("Unknown token"));
}
}