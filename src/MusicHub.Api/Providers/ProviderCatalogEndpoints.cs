using System.Security.Claims;
using MusicHub.Api.Discovery;
using MusicHub.Application.Providers;
using MusicHub.Contracts.Providers;

namespace MusicHub.Api.Providers;

public static class ProviderCatalogEndpoints
{
    public static IEndpointRouteBuilder MapProviderCatalogEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/v1/providers",
            async (ClaimsPrincipal principal, IProviderRegistry registry, HttpContext httpContext,
                CancellationToken cancellationToken) =>
            {
                var consumerId = ConsumerIdentity.GetConsumerId(principal);
                if (string.IsNullOrWhiteSpace(consumerId))
                    return Results.Unauthorized();

                var providers = await registry.GetAvailableProvidersAsync(consumerId, cancellationToken);
                return Results.Ok(new ProviderCatalogResponse(providers, httpContext.TraceIdentifier));
            })
            .WithName("ListAvailableProviders")
            .WithTags("Providers")
            .RequireAuthorization();
        return endpoints;
    }
}
