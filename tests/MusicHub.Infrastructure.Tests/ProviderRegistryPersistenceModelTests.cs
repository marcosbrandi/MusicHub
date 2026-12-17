using Microsoft.EntityFrameworkCore;
using Xunit;
using MusicHub.Infrastructure.Persistence;

namespace MusicHub.Infrastructure.Tests;

public sealed class ProviderRegistryPersistenceModelTests
{
    [Fact]
    public void Model_UsesPostgreSqlAndMapsAllRegistryAggregates()
    {
        var options = new DbContextOptionsBuilder<MusicHubDbContext>()
            .UseNpgsql("Host=localhost;Database=musichub;Username=test;Password=test")
            .Options;

        using var context = new MusicHubDbContext(options);
        var model = context.Model;

        Assert.Equal("provider_definitions", model.FindEntityType(typeof(ProviderDefinitionEntity))!.GetTableName());
        Assert.Equal("provider_capabilities", model.FindEntityType(typeof(ProviderCapabilityEntity))!.GetTableName());
        Assert.Equal("consumer_applications", model.FindEntityType(typeof(ConsumerApplicationEntity))!.GetTableName());
        Assert.Equal("application_provider_grants", model.FindEntityType(typeof(ApplicationProviderGrantEntity))!.GetTableName());
        Assert.Equal("application_provider_grant_capabilities", model.FindEntityType(typeof(ApplicationProviderGrantCapabilityEntity))!.GetTableName());
        Assert.Equal("provider_registry_audit_entries", model.FindEntityType(typeof(ProviderRegistryAuditEntryEntity))!.GetTableName());
    }

    [Fact]
    public void Model_UsesConcurrencyTokensAndJsonbAuditChanges()
    {
        var options = new DbContextOptionsBuilder<MusicHubDbContext>()
            .UseNpgsql("Host=localhost;Database=musichub;Username=test;Password=test")
            .Options;

        using var context = new MusicHubDbContext(options);
        var model = context.Model;

        var providerVersion = model.FindEntityType(typeof(ProviderDefinitionEntity))!
            .FindProperty(nameof(ProviderDefinitionEntity.Version));
        var grantVersion = model.FindEntityType(typeof(ApplicationProviderGrantEntity))!
            .FindProperty(nameof(ApplicationProviderGrantEntity.Version));
        var auditChanges = model.FindEntityType(typeof(ProviderRegistryAuditEntryEntity))!
            .FindProperty(nameof(ProviderRegistryAuditEntryEntity.ChangesJson));

        Assert.True(providerVersion!.IsConcurrencyToken);
        Assert.True(grantVersion!.IsConcurrencyToken);
        Assert.Equal("jsonb", auditChanges!.GetColumnType());
    }
}
