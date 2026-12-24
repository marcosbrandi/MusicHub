using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MusicHub.Application.Providers;
using MusicHub.Contracts.Providers;
using Xunit;

namespace MusicHub.Api.Tests;

public sealed class ProviderCatalogEndpointTests
{
    private const string CatalogRoute = "/api/v1/providers";

    [Fact]
    public async Task ReturnsUnauthorizedWhenConsumerIsNotAuthenticated()
    {
        using var factory = new ProviderCatalogApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(CatalogRoute);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(factory.Registry.LastConsumerId);
    }

    [Fact]
    public async Task ResolvesConsumerFromClientIdClaim()
    {
        using var factory = new ProviderCatalogApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Consumer", "consumer-1");

        var response = await client.GetAsync(CatalogRoute);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("consumer-1", factory.Registry.LastConsumerId);
        var payload = await response.Content.ReadFromJsonAsync<ProviderCatalogResponse>();
        Assert.NotNull(payload);
        Assert.Equal("catalog-a", Assert.Single(payload.Providers).Key);
        Assert.False(string.IsNullOrWhiteSpace(payload.CorrelationId));
    }

    [Fact]
    public async Task ResolvesConsumerFromNameIdentifierWhenClientIdIsAbsent()
    {
        using var factory = new ProviderCatalogApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Authenticated", "true");
        client.DefaultRequestHeaders.Add("X-Test-Subject", "consumer-subject");

        var response = await client.GetAsync(CatalogRoute);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("consumer-subject", factory.Registry.LastConsumerId);
    }

    [Fact]
    public async Task ReturnsUnauthorizedWhenAuthenticatedPrincipalHasNoConsumerIdentity()
    {
        using var factory = new ProviderCatalogApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Authenticated", "true");

        var response = await client.GetAsync(CatalogRoute);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(factory.Registry.LastConsumerId);
    }

    private sealed class ProviderCatalogApiFactory : WebApplicationFactory<Program>
    {
        public FakeProviderRegistry Registry { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IProviderRegistry>();
                services.AddSingleton<IProviderRegistry>(Registry);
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

    private sealed class FakeProviderRegistry : IProviderRegistry
    {
        public string? LastConsumerId { get; private set; }

        public Task<IReadOnlyList<ProviderSummary>> GetAvailableProvidersAsync(
            string consumerId, CancellationToken cancellationToken)
        {
            LastConsumerId = consumerId;
            IReadOnlyList<ProviderSummary> providers =
            [
                new("catalog-a", "Catalog A", new Uri("https://catalog-a.example"),
                    ["releases.search"])
            ];
            return Task.FromResult(providers);
        }
    }

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        public const string SchemeName = "TestConsumer";

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new List<Claim>();
            if (Request.Headers.TryGetValue("X-Test-Consumer", out var consumerId))
                claims.Add(new Claim("client_id", consumerId.ToString()));
            if (Request.Headers.TryGetValue("X-Test-Subject", out var subject))
                claims.Add(new Claim(ClaimTypes.NameIdentifier, subject.ToString()));

            if (claims.Count == 0 && !Request.Headers.ContainsKey("X-Test-Authenticated"))
                return Task.FromResult(AuthenticateResult.NoResult());

            var identity = new ClaimsIdentity(claims, SchemeName);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, SchemeName);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
