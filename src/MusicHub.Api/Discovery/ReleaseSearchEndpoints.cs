using System.Security.Claims;
using MusicHub.Application.Discovery;
using MusicHub.Contracts.Discovery;

namespace MusicHub.Api.Discovery;

public static class ReleaseSearchEndpoints
{
    public static IEndpointRouteBuilder MapReleaseSearchEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/v1/discovery/releases/search",
            async (ReleaseSearchRequest request, ClaimsPrincipal principal,
                SearchReleasesHandler handler, HttpContext httpContext,
                CancellationToken cancellationToken) =>
            {
                var consumerId = ConsumerIdentity.GetConsumerId(principal);
                if (string.IsNullOrWhiteSpace(consumerId))
                    return Results.Unauthorized();

                var correlationId = httpContext.TraceIdentifier;
                try
                {
                    var response = await handler.HandleAsync(request, consumerId, correlationId, cancellationToken);
                    return Results.Ok(response);
                }
                catch (ProviderNotAvailableException)
                {
                    return Results.Problem(statusCode: StatusCodes.Status403Forbidden,
                        title: "Provider is not available.", extensions: new Dictionary<string, object?>
                        { ["code"] = "provider_not_available", ["correlationId"] = correlationId });
                }
                catch (InvalidDiscoveryRequestException exception)
                {
                    return Results.Problem(statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid discovery request.", detail: exception.Message,
                        extensions: new Dictionary<string, object?>
                        { ["code"] = exception.Code, ["correlationId"] = correlationId });
                }
            })
            .WithName("SearchReleases")
            .WithTags("Discovery")
            .RequireAuthorization();
        return endpoints;
    }
}
