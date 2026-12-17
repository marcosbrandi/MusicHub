using Microsoft.Extensions.Options;
using MusicHub.Application.Providers;
using MusicHub.Infrastructure.Providers;
using Xunit;

namespace MusicHub.Infrastructure.Tests;

public sealed class ConfiguredProviderRegistryTests
{
    [Fact]
    public async Task ReturnsOnlyGloballyEnabledProvidersGrantedToConsumer()
    {
        var options = new ProviderRegistryOptions
        {
            Providers =
            [
                new() { Key = "catalog-a", DisplayName = "Catalog A", IsEnabled = true,
                    Website = "https://catalog-a.example", Capabilities = [ProviderCapabilities.ReleaseSearch] },
                new() { Key = "catalog-b", DisplayName = "Catalog B", IsEnabled = false,
                    Capabilities = [ProviderCapabilities.ReleaseSearch] },
                new() { Key = "catalog-c", DisplayName = "Catalog C", IsEnabled = true,
                    Capabilities = [ProviderCapabilities.ArtistSearch] }
            ],
            ApplicationGrants =
            [
                new() { ConsumerId = "app-one", ProviderKeys = ["catalog-a", "catalog-b", "catalog-c"] },
                new() { ConsumerId = "app-two", ProviderKeys = ["catalog-c"] }
            ]
        };
        var registry = new ConfiguredProviderRegistry(new TestOptionsMonitor<ProviderRegistryOptions>(options));

        var providers = await registry.GetAvailableProvidersAsync("app-one", CancellationToken.None);
        var provider = Assert.Single(providers);

        Assert.Equal("catalog-a", provider.Key);
        Assert.Equal("Catalog A", provider.DisplayName);
        Assert.Equal("https://catalog-a.example/", provider.Website?.ToString());
    }

    [Fact]
    public async Task GrantsAreScopedToCapabilityAndConsumer()
    {
        var options = new ProviderRegistryOptions
        {
            Providers =
            [
                new() { Key = "catalog-a", DisplayName = "Catalog A", IsEnabled = true,
                    Capabilities = [ProviderCapabilities.ReleaseSearch, ProviderCapabilities.ArtistSearch] }
            ],
            ApplicationGrants =
            [
                new() { ConsumerId = "app-one", ProviderKeys = ["catalog-a"] }
            ]
        };
        var registry = new ConfiguredProviderRegistry(new TestOptionsMonitor<ProviderRegistryOptions>(options));

        var releaseProviders = await registry.GetEnabledProviderKeysAsync(
            "app-one", ProviderCapabilities.ReleaseSearch, CancellationToken.None);
        var trackProviders = await registry.GetEnabledProviderKeysAsync(
            "app-one", ProviderCapabilities.TrackSearch, CancellationToken.None);
        var otherAppProviders = await registry.GetEnabledProviderKeysAsync(
            "app-two", ProviderCapabilities.ReleaseSearch, CancellationToken.None);

        Assert.Contains("catalog-a", releaseProviders);
        Assert.Empty(trackProviders);
        Assert.Empty(otherAppProviders);
    }

    [Fact]
    public async Task DoesNotExposeNonHttpsProviderWebsite()
    {
        var options = new ProviderRegistryOptions
        {
            Providers =
            [
                new() { Key = "catalog-a", DisplayName = "Catalog A", IsEnabled = true,
                    Website = "http://catalog-a.example", Capabilities = [ProviderCapabilities.ReleaseSearch] }
            ],
            ApplicationGrants = [new() { ConsumerId = "app-one", ProviderKeys = ["catalog-a"] }]
        };
        var registry = new ConfiguredProviderRegistry(new TestOptionsMonitor<ProviderRegistryOptions>(options));

        var provider = Assert.Single(await registry.GetAvailableProvidersAsync("app-one", CancellationToken.None));

        Assert.Null(provider.Website);
    }

    private sealed class TestOptionsMonitor<T>(T value) : IOptionsMonitor<T>
    {
        public T CurrentValue => value;
        public T Get(string? name) => value;
        public IDisposable? OnChange(Action<T, string?> listener) => null;
    }
}
