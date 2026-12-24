using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MusicHub.Api.Discovery;
using MusicHub.Application.Discovery;
using MusicHub.Contracts.Discovery;
using Xunit;

namespace MusicHub.Api.Tests;

public sealed class ReleaseSearchEndpointTests
{
    private const string SearchRoute = "/api/v1/discovery/releases/search";

    [Fact]
    public async Task ReturnsUnauthorizedWhenConsumerIsNotAuthenticated()
    {
        using var factory = new DiscoveryApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(SearchRoute,
            new ReleaseSearchRequest(Query: "The Wall"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ReturnsForbiddenForExplicitProviderWithoutRegisteredAdapter()
    {
        using var factory = new DiscoveryApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Consumer", "consumer-1");

        var response = await client.PostAsJsonAsync(SearchRoute,
            new ReleaseSearchRequest(Query: "The Wall", Providers: ["spotify"]));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("provider_not_available", body.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ReturnsBadRequestForInvalidSearchCriteria()
    {
        using var factory = new DiscoveryApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Consumer", "consumer-1");

        var response = await client.PostAsJsonAsync(SearchRoute, new ReleaseSearchRequest());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("search_criteria_required", body.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ReturnsSuccessfulEmptyResponseWhenNoProviderAdapterIsEligible()
    {
        using var factory = new DiscoveryApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Consumer", "consumer-1");

        var response = await client.PostAsJsonAsync(SearchRoute,
            new ReleaseSearchRequest(Query: "The Wall"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<DiscoverySearchResponse<ReleaseSearchResult>>();
        Assert.NotNull(payload);
        Assert.Empty(payload.Results);
        Assert.False(string.IsNullOrWhiteSpace(payload.CorrelationId));
    }

    private sealed class DiscoveryApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IConsumerProviderAccess>();
                services.AddSingleton<IConsumerProviderAccess, TestProviderAccess>();
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthenticationHandler.SchemeName;
                    options.DefaultChallengeScheme = TestAuthenticationHandler.SchemeName;
                    options.DefaultForbidScheme = TestAuthenticationHandler.SchemeName;
                }).AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                    TestAuthenticationHandler.SchemeName, _ => { });
            });
        }
    }

    private sealed class TestProviderAccess : IConsumerProviderAccess
    {
        public Task<IReadOnlySet<string>> GetEnabledProviderKeysAsync(
            string consumerId, string capability, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlySet<string>>(
                new HashSet<string>(["spotify"], StringComparer.OrdinalIgnoreCase));
    }

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        public const string SchemeName = "TestConsumer";

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("X-Test-Consumer"))
                return Task.FromResult(AuthenticateResult.NoResult());

            var identity = new ClaimsIdentity(
                [new Claim("client_id", Request.Headers["X-Test-Consumer"].ToString())],
                SchemeName);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, SchemeName);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
