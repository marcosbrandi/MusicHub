using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Infrastructure;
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
        Assert.Equal("consumer_application_identity_bindings", model.FindEntityType(typeof(ConsumerApplicationIdentityBindingEntity))!.GetTableName());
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

    [Fact]
    public void Model_ConstrainsGrantCapabilitiesToTheirGrantProviderAndDeclaredCapability()
    {
        var model = CreateModel();
        var entity = model.FindEntityType(typeof(ApplicationProviderGrantCapabilityEntity))!;
        var foreignKeys = entity.GetForeignKeys().ToArray();

        Assert.Contains(foreignKeys, foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(ApplicationProviderGrantEntity) &&
            foreignKey.Properties.Select(property => property.Name)
                .SequenceEqual([
                    nameof(ApplicationProviderGrantCapabilityEntity.GrantId),
                    nameof(ApplicationProviderGrantCapabilityEntity.ProviderDefinitionId)]) &&
            foreignKey.PrincipalKey.Properties.Select(property => property.Name)
                .SequenceEqual([
                    nameof(ApplicationProviderGrantEntity.Id),
                    nameof(ApplicationProviderGrantEntity.ProviderDefinitionId)]));

        Assert.Contains(foreignKeys, foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(ProviderCapabilityEntity) &&
            foreignKey.Properties.Select(property => property.Name)
                .SequenceEqual([
                    nameof(ApplicationProviderGrantCapabilityEntity.ProviderDefinitionId),
                    nameof(ApplicationProviderGrantCapabilityEntity.CapabilityKey)]) &&
            foreignKey.PrincipalKey.Properties.Select(property => property.Name)
                .SequenceEqual([
                    nameof(ProviderCapabilityEntity.ProviderDefinitionId),
                    nameof(ProviderCapabilityEntity.CapabilityKey)]));
    }

    [Fact]
    public void Model_MapsIdentityBindingsWithUniqueActiveIssuerAndApplicationIdentifier()
    {
        var model = CreateModel();
        var entity = model.FindEntityType(typeof(ConsumerApplicationIdentityBindingEntity))!;
        var uniqueIndex = Assert.Single(entity.GetIndexes(), index =>
            index.IsUnique &&
            index.Properties.Select(property => property.Name).SequenceEqual([
                nameof(ConsumerApplicationIdentityBindingEntity.IssuerAuthority),
                nameof(ConsumerApplicationIdentityBindingEntity.ExternalApplicationIdentifier)]));

        Assert.Equal("\"revoked_at\" IS NULL", uniqueIndex.GetFilter());
        Assert.Contains(entity.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(ConsumerApplicationEntity) &&
            foreignKey.Properties.Single().Name == nameof(ConsumerApplicationIdentityBindingEntity.ConsumerApplicationId));
    }

    [Fact]
    public void Model_UsesSingleGrantLifecycleAndRequiresRevocationTimestampOnlyForRevoked()
    {
        var model = CreateModel();
        var entity = model.FindEntityType(typeof(ApplicationProviderGrantEntity))!;
        var status = entity.FindProperty(nameof(ApplicationProviderGrantEntity.Status));

        Assert.NotNull(status);
        Assert.Null(entity.FindProperty("IsEnabled"));
        Assert.Equal(typeof(string), status!.GetProviderClrType());
        Assert.Equal(20, status.GetMaxLength());

        var check = Assert.Single(entity.GetCheckConstraints(), constraint =>
            constraint.Name == "ck_application_provider_grants_status_revocation");
        Assert.Contains("status IN ('Enabled', 'Disabled', 'Revoked')", check.Sql);
        Assert.Contains("revoked_at IS NOT NULL", check.Sql);
    }

    [Fact]
    public void Model_AllowsReplacementGrantOnlyAfterPreviousGrantIsRevoked()
    {
        var model = CreateModel();
        var entity = model.FindEntityType(typeof(ApplicationProviderGrantEntity))!;
        var index = Assert.Single(entity.GetIndexes(), candidate =>
            candidate.IsUnique &&
            candidate.Properties.Select(property => property.Name).SequenceEqual([
                nameof(ApplicationProviderGrantEntity.ConsumerApplicationId),
                nameof(ApplicationProviderGrantEntity.ProviderDefinitionId)]));

        Assert.Equal("\"status\" <> 'Revoked'", index.GetFilter());
    }

    [Fact]
    public void Model_RequiresCanonicalLowercaseProviderKeysAndUniqueValues()
    {
        var model = CreateModel();
        var entity = model.FindEntityType(typeof(ProviderDefinitionEntity))!;
        var index = Assert.Single(entity.GetIndexes(), candidate =>
            candidate.IsUnique &&
            candidate.Properties.Single().Name == nameof(ProviderDefinitionEntity.ProviderKey));
        var check = Assert.Single(entity.GetCheckConstraints(), constraint =>
            constraint.Name == "ck_provider_definitions_provider_key_lowercase");

        Assert.True(index.IsUnique);
        Assert.Contains("provider_key = lower(provider_key)", check.Sql);
    }

    [Fact]
    public void Model_MapsRequiredProviderAndGrantActorMetadata()
    {
        var model = CreateModel();
        foreach (var type in new[] { typeof(ProviderDefinitionEntity), typeof(ApplicationProviderGrantEntity) })
        {
            var entity = model.FindEntityType(type)!;
            Assert.False(entity.FindProperty("CreatedBy")!.IsNullable);
            Assert.False(entity.FindProperty("UpdatedBy")!.IsNullable);
            Assert.Equal(300, entity.FindProperty("CreatedBy")!.GetMaxLength());
            Assert.Equal(300, entity.FindProperty("UpdatedBy")!.GetMaxLength());
        }
    }

    private static IModel CreateModel()
    {
        var options = new DbContextOptionsBuilder<MusicHubDbContext>()
            .UseNpgsql("Host=localhost;Database=musichub;Username=test;Password=test")
            .Options;

        using var context = new MusicHubDbContext(options);
        return context.GetService<IDesignTimeModel>().Model;
    }
}
