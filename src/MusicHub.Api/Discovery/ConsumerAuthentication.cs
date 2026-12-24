using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace MusicHub.Api.Discovery;

public static class ConsumerAuthenticationDefaults
{
    public const string Scheme = "Consumer";
}

public sealed class ClosedConsumerAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() =>
        Task.FromResult(AuthenticateResult.NoResult());
}

public static class ConsumerIdentity
{
    public static string? GetConsumerId(ClaimsPrincipal principal) =>
        principal.FindFirstValue("client_id") ??
        principal.FindFirstValue(ClaimTypes.NameIdentifier);
}
