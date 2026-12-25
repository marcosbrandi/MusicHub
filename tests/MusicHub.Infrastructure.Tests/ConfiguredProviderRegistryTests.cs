using Microsoft.Extensions.Options;
using MusicHub.Application.Discovery;
using MusicHub.Application.Providers;
using MusicHub.Contracts.Discovery;
using MusicHub.Infrastructure.Providers;
using Xunit;

namespace MusicHub.Infrastructure.Tests;

public sealed class ConfiguredProviderRegistryTests
{
    [Fact]
    public async Task ReturnsOnlyGloballyEnabledProvidersGrantedToConsumerAndOnlyGrantedCapabilities()
    {
        var options = new ProviderRegistryOptions
        {
            Providers =
            [
                new() { Key = "catalog-a", DisplayName = "Catalog A", IsEnabled = true,
                    Website = "https://catalog-a.example",
                    Capabilities = [ProviderCapabilities.ReleaseSearch, ProviderCapabilities.ArtistSearch] },
                new() { Key = "catalog-b", DisplayName = "Catalog B", IsEnabled = false,
                    Capabilities = [ProviderCapabilities.ReleaseSearch] },
                new() { Key = "catalog-c", DisplayName = "Catalog C", IsEnabled = true,
                    Capabilities = [ProviderCapabilities.ArtistSearch] }
            ],
            ApplicationGrants =
            [
                new()
                {
                    ConsumerId = "app-one",
                    Providers =
                    [
                        new() { ProviderKey = "catalog-a", Capabilities = [ProviderCapabilities.ReleaseSearch] },
                        new() { ProviderKey = "catalog-b", Capabilities = [ProviderCapabilities.ReleaseSearch] }
                    ]
                },
                new()
                {
                    ConsumerId = "app-two",
                    Providers = [new() { ProviderKey = "catalog-c", Capabilities = [ProviderCapabilities.ArtistSearch] }]
                }
            ]
        };
        var registry = new ConfiguredProviderRegistry(new TestOptionsMonitor<ProviderRegistryOptions>(options),
            [new TestReleaseSearchAdapter(new("catalog-a", "Catalog A"),
                new HashSet<string>([ProviderCapabilities.ReleaseSearch], StringComparer.OrdinalIgnoreCase))]);

        var provider = Assert.Single(await registry.GetAvailableProvidersAsync("app-one", CancellationToken.None));

        Assert.Equal("catalog-a", provider.Key);
        Assert.Equal("Catalog A", provider.DisplayName);
        Assert.Equal("https://catalog-a.example/", provider.Website?.ToString());
        Assert.Equal([ProviderCapabilities.ReleaseSearch], provider.Capabilities);
    }

    [Fact]
    public async Task DoesNotAdvertiseConfiguredAndGrantedProviderWhenRuntimeAdapterIsAbsent()
    {
        var options = CreateOptions([ProviderCapabilities.ReleaseSearch], [ProviderCapabilities.ReleaseSearch]);
        var registry = new ConfiguredProviderRegistry(
            new TestOptionsMonitor<ProviderRegistryOptions>(options), []);

        var providers = await registry.GetAvailableProvidersAsync("app-one", CancellationToken.None);
        var enabledKeys = await registry.GetEnabledProviderKeysAsync(
            "app-one", ProviderCapabilities.ReleaseSearch, CancellationToken.None);

        Assert.Empty(providers);
        Assert.Empty(enabledKeys);
    }

    [Fact]
    public async Task DoesNotAdvertiseReleaseSearchWhenOnlyGenericAdapterDeclaresTheCapability()
    {
        var options = CreateOptions([ProviderCapabilities.ReleaseSearch], [ProviderCapabilities.ReleaseSearch]);
        var genericAdapter = new TestAdapter("catalog-a",
            new HashSet<string>([ProviderCapabilities.ReleaseSearch], StringComparer.OrdinalIgnoreCase));
        var registry = new ConfiguredProviderRegistry(
            new TestOptionsMonitor<ProviderRegistryOptions>(options), [genericAdapter]);

        var providers = await registry.GetAvailableProvidersAsync("app-one", CancellationToken.None);
        var enabledKeys = await registry.GetEnabledProviderKeysAsync(
            "app-one", ProviderCapabilities.ReleaseSearch, CancellationToken.None);

        Assert.Empty(providers);
        Assert.Empty(enabledKeys);
    }

    [Fact]
    public async Task AdvertisesOnlyCapabilitiesImplementedByRegisteredRuntimeAdapter()
    {
        var options = CreateOptions(
            [ProviderCapabilities.ReleaseSearch, ProviderCapabilities.ArtistSearch],
            [ProviderCapabilities.ReleaseSearch, ProviderCapabilities.ArtistSearch]);
        var registry = new ConfiguredProviderRegistry(
            new TestOptionsMonitor<ProviderRegistryOptions>(options),
            [new TestReleaseSearchAdapter(new("catalog-a", "Catalog A"),
                new HashSet<string>([ProviderCapabilities.ReleaseSearch], StringComparer.OrdinalIgnoreCase))]);

        var provider = Assert.Single(await registry.GetAvailableProvidersAsync("app-one", CancellationToken.None));

        Assert.Equal([ProviderCapabilities.ReleaseSearch], provider.Capabilities);
    }

    [Fact]
    public async Task GrantsAreScopedToCapabilityAndConsumer()
    {
        var options = CreateOptions(
            [ProviderCapabilities.ReleaseSearch, ProviderCapabilities.ArtistSearch],
            [ProviderCapabilities.ReleaseSearch]);
        var registry = new ConfiguredProviderRegistry(new TestOptionsMonitor<ProviderRegistryOptions>(options),
            [new TestReleaseSearchAdapter(new("catalog-a", "Catalog A"),
                new HashSet<string>([ProviderCapabilities.ReleaseSearch], StringComparer.OrdinalIgnoreCase))]);

        var releaseProviders = await registry.GetEnabledProviderKeysAsync(
            "app-one", ProviderCapabilities.ReleaseSearch, CancellationToken.None);
        var artistProviders = await registry.GetEnabledProviderKeysAsync(
            "app-one", ProviderCapabilities.ArtistSearch, CancellationToken.None);
        var otherAppProviders = await registry.GetEnabledProviderKeysAsync(
            "app-two", ProviderCapabilities.ReleaseSearch, CancellationToken.None);

        Assert.Contains("catalog-a", releaseProviders);
        Assert.Empty(artistProviders);
        Assert.Empty(otherAppProviders);
    }

    [Fact]
    public async Task RejectsDuplicateRuntimeAdapterKeysInsteadOfAdvertisingAmbiguousProvider()
    {
        var options = CreateOptions([ProviderCapabilities.ReleaseSearch], [ProviderCapabilities.ReleaseSearch]);
        var capabilities = new HashSet<string>([ProviderCapabilities.ReleaseSearch], StringComparer.OrdinalIgnoreCase);
        var registry = new ConfiguredProviderRegistry(new TestOptionsMonitor<ProviderRegistryOptions>(options),
            [new TestReleaseSearchAdapter(new("catalog-a", "First"), capabilities),
             new TestReleaseSearchAdapter(new("CATALOG-A", "Second"), capabilities)]);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            registry.GetAvailableProvidersAsync("app-one", CancellationToken.None));
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            registry.GetEnabledProviderKeysAsync("app-one", ProviderCapabilities.ReleaseSearch, CancellationToken.None));
    }

    private static ProviderRegistryOptions CreateOptions(
        IReadOnlyList<string> providerCapabilities,
        IReadOnlyList<string> grantedCapabilities) =>
        new()
        {
            Providers =
            [
                new()
                {
                    Key = "catalog-a",
                    DisplayName = "Catalog A",
                    IsEnabled = true,
                    Capabilities = [.. providerCapabilities]
                }
            ],
            ApplicationGrants =
            [
                new()
                {
                    ConsumerId = "app-one",
                    Providers =
                    [
                        new()
                        {
                            ProviderKey = "catalog-a",
                            Capabilities = [.. grantedCapabilities]
                        }
                    ]
                }
            ]
        };

    private sealed record TestAdapter(string ProviderKey, IReadOnlySet<string> Capabilities)
        : IProviderCapabilityAdapter;

    private sealed class TestReleaseSearchAdapter(
        ProviderReference provider,
        IReadOnlySet<string> capabilities) : IReleaseSearchProvider
    {
        public ProviderReference Provider { get; } = provider;
        public IReadOnlySet<string> Capabilities { get; } = capabilities;

        public Task<ProviderSearchResult<ReleaseSearchResult>> SearchAsync(
            ReleaseProviderSearchRequest request, CancellationToken cancellationToken) =>
            Task.FromResult(new ProviderSearchResult<ReleaseSearchResult>(
                Provider, [], ProviderSearchStatus.Succeeded));
    }

    private sealed class TestOptionsMonitor<T>(T value) : IOptionsMonitor<T>
    {
        public T CurrentValue => value;
        public T Get(string? name) => value;
        public IDisposable? OnChange(Action<T, string?> listener) => null;
    }
}
