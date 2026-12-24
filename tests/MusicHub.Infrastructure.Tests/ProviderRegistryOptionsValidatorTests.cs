using MusicHub.Application.Providers;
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
                new() { Key = "catalog", DisplayName = "Catalog", Capabilities = [ProviderCapabilities.ReleaseSearch] },
                new() { Key = "CATALOG", DisplayName = "Catalog Duplicate", Capabilities = [ProviderCapabilities.ReleaseSearch] }
            ]
        };

        Assert.False(ProviderRegistryOptionsValidator.IsValid(options));
    }

    [Fact]
    public void RejectsGrantsForUnknownProviders()
    {
        var options = new ProviderRegistryOptions
        {
            ApplicationGrants =
            [
                new()
                {
                    ConsumerId = "app-one",
                    Providers = [new() { ProviderKey = "missing", Capabilities = [ProviderCapabilities.ReleaseSearch] }]
                }
            ]
        };

        Assert.False(ProviderRegistryOptionsValidator.IsValid(options));
    }

    [Fact]
    public void RejectsCapabilitiesNotDeclaredByProvider()
    {
        var options = new ProviderRegistryOptions
        {
            Providers = [new() { Key = "catalog", DisplayName = "Catalog", Capabilities = [ProviderCapabilities.ReleaseSearch] }],
            ApplicationGrants =
            [
                new()
                {
                    ConsumerId = "app-one",
                    Providers = [new() { ProviderKey = "catalog", Capabilities = [ProviderCapabilities.TrackSearch] }]
                }
            ]
        };

        Assert.False(ProviderRegistryOptionsValidator.IsValid(options));
    }

    [Fact]
    public void RejectsNonHttpsWebsites()
    {
        var options = new ProviderRegistryOptions
        {
            Providers =
            [
                new() { Key = "catalog", DisplayName = "Catalog", Website = "http://catalog.example",
                    Capabilities = [ProviderCapabilities.ReleaseSearch] }
            ]
        };

        Assert.False(ProviderRegistryOptionsValidator.IsValid(options));
    }

    [Fact]
    public void RejectsWebsitesWithEmbeddedCredentials()
    {
        var options = new ProviderRegistryOptions
        {
            Providers =
            [
                new()
                {
                    Key = "catalog",
                    DisplayName = "Catalog",
                    Website = "https://user:secret@catalog.example",
                    Capabilities = [ProviderCapabilities.ReleaseSearch]
                }
            ]
        };

        Assert.False(ProviderRegistryOptionsValidator.IsValid(options));
    }

    [Fact]
    public void RejectsNullConfigurationCollectionsAndEntries()
    {
        Assert.False(ProviderRegistryOptionsValidator.IsValid(null));

        Assert.False(ProviderRegistryOptionsValidator.IsValid(
            new ProviderRegistryOptions { Providers = null! }));

        Assert.False(ProviderRegistryOptionsValidator.IsValid(
            new ProviderRegistryOptions { ApplicationGrants = null! }));

        Assert.False(ProviderRegistryOptionsValidator.IsValid(
            new ProviderRegistryOptions { Providers = [null!] }));

        Assert.False(ProviderRegistryOptionsValidator.IsValid(
            new ProviderRegistryOptions
            {
                Providers = [new() { Key = "catalog", DisplayName = "Catalog", Capabilities = null! }]
            }));

        Assert.False(ProviderRegistryOptionsValidator.IsValid(
            new ProviderRegistryOptions { ApplicationGrants = [null!] }));

        Assert.False(ProviderRegistryOptionsValidator.IsValid(
            new ProviderRegistryOptions
            {
                ApplicationGrants = [new() { ConsumerId = "app-one", Providers = null! }]
            }));

        Assert.False(ProviderRegistryOptionsValidator.IsValid(
            new ProviderRegistryOptions
            {
                Providers = [new() { Key = "catalog", DisplayName = "Catalog",
                    Capabilities = [ProviderCapabilities.ReleaseSearch] }],
                ApplicationGrants =
                [
                    new()
                    {
                        ConsumerId = "app-one",
                        Providers = [new() { ProviderKey = "catalog", Capabilities = null! }]
                    }
                ]
            }));
    }
}
