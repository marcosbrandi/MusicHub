using MusicHub.Infrastructure.Providers;
using Xunit;

namespace MusicHub.Infrastructure.Tests;

public sealed class ProviderRegistryOptionsValidatorTests
{
    [Fact]
    public void AcceptsEmptyDefaultRegistry() =>
        Assert.True(ProviderRegistryOptionsValidator.IsValid(new ProviderRegistryOptions()));

    [Fact]
    public void RejectsDuplicateProviderKeys()
    {
        var options = new ProviderRegistryOptions
        {
            Providers =
            [
                new() { Key = "catalog", DisplayName = "Catalog", Capabilities = ["releases.search"] },
                new() { Key = "CATALOG", DisplayName = "Catalog Duplicate", Capabilities = ["releases.search"] }
            ]
        };

        Assert.False(ProviderRegistryOptionsValidator.IsValid(options));
    }

    [Fact]
    public void RejectsGrantsForUnknownProviders()
    {
        var options = new ProviderRegistryOptions
        {
            ApplicationGrants = [new() { ConsumerId = "app-one", ProviderKeys = ["missing"] }]
        };

        Assert.False(ProviderRegistryOptionsValidator.IsValid(options));
    }

    [Fact]
    public void RejectsUnknownCapabilities()
    {
        var options = new ProviderRegistryOptions
        {
            Providers = [new() { Key = "catalog", DisplayName = "Catalog", Capabilities = ["tracks.play"] }]
        };

        Assert.False(ProviderRegistryOptionsValidator.IsValid(options));
    }
}
