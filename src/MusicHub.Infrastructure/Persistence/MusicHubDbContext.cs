using Microsoft.EntityFrameworkCore;

namespace MusicHub.Infrastructure.Persistence;

public sealed class MusicHubDbContext(DbContextOptions<MusicHubDbContext> options) : DbContext(options)
{
    public DbSet<ProviderDefinitionEntity> ProviderDefinitions => Set<ProviderDefinitionEntity>();
    public DbSet<ProviderCapabilityEntity> ProviderCapabilities => Set<ProviderCapabilityEntity>();
    public DbSet<ConsumerApplicationEntity> ConsumerApplications => Set<ConsumerApplicationEntity>();
    public DbSet<ConsumerApplicationIdentityBindingEntity> ConsumerApplicationIdentityBindings => Set<ConsumerApplicationIdentityBindingEntity>();
    public DbSet<ApplicationProviderGrantEntity> ApplicationProviderGrants => Set<ApplicationProviderGrantEntity>();
    public DbSet<ApplicationProviderGrantCapabilityEntity> ApplicationProviderGrantCapabilities => Set<ApplicationProviderGrantCapabilityEntity>();
    public DbSet<ProviderRegistryAuditEntryEntity> ProviderRegistryAuditEntries => Set<ProviderRegistryAuditEntryEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProviderDefinitionEntity>(entity =>
        {
            entity.ToTable("provider_definitions", table =>
                table.HasCheckConstraint(
                    "ck_provider_definitions_provider_key_lowercase",
                    "provider_key = lower(provider_key)"));
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.ProviderKey).HasColumnName("provider_key").HasMaxLength(100).IsRequired();
            entity.Property(x => x.DisplayName).HasColumnName("display_name").HasMaxLength(200).IsRequired();
            entity.Property(x => x.Website).HasColumnName("website").HasMaxLength(2048);
            entity.Property(x => x.IsEnabled).HasColumnName("is_enabled");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            entity.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(300).IsRequired();
            entity.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(300).IsRequired();
            entity.Property(x => x.Version).HasColumnName("version").IsConcurrencyToken();
            entity.HasIndex(x => x.ProviderKey).IsUnique();
        });

        modelBuilder.Entity<ProviderCapabilityEntity>(entity =>
        {
            entity.ToTable("provider_capabilities");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.ProviderDefinitionId).HasColumnName("provider_definition_id");
            entity.Property(x => x.CapabilityKey).HasColumnName("capability_key").HasMaxLength(100).IsRequired();
            entity.HasAlternateKey(x => new { x.ProviderDefinitionId, x.CapabilityKey });
            entity.HasOne(x => x.Provider).WithMany(x => x.Capabilities)
                .HasForeignKey(x => x.ProviderDefinitionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ConsumerApplicationEntity>(entity =>
        {
            entity.ToTable("consumer_applications");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.DisplayName).HasColumnName("display_name").HasMaxLength(200).IsRequired();
            entity.Property(x => x.IsEnabled).HasColumnName("is_enabled");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            entity.Property(x => x.Version).HasColumnName("version").IsConcurrencyToken();
        });

        modelBuilder.Entity<ConsumerApplicationIdentityBindingEntity>(entity =>
        {
            entity.ToTable("consumer_application_identity_bindings", table =>
                table.HasCheckConstraint(
                    "ck_consumer_application_identity_bindings_not_empty",
                    "length(trim(issuer_authority)) > 0 AND length(trim(external_application_identifier)) > 0"));
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.ConsumerApplicationId).HasColumnName("consumer_application_id");
            entity.Property(x => x.IssuerAuthority).HasColumnName("issuer_authority").HasMaxLength(500).IsRequired();
            entity.Property(x => x.ExternalApplicationIdentifier).HasColumnName("external_application_identifier").HasMaxLength(300).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            entity.HasIndex(x => new { x.IssuerAuthority, x.ExternalApplicationIdentifier })
                .IsUnique()
                .HasFilter("\"revoked_at\" IS NULL");
            entity.HasOne(x => x.ConsumerApplication).WithMany(x => x.IdentityBindings)
                .HasForeignKey(x => x.ConsumerApplicationId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ApplicationProviderGrantEntity>(entity =>
        {
            entity.ToTable("application_provider_grants", table =>
                table.HasCheckConstraint(
                    "ck_application_provider_grants_status_revocation",
                    "status IN ('Enabled', 'Disabled', 'Revoked') AND ((status = 'Revoked' AND revoked_at IS NOT NULL) OR (status <> 'Revoked' AND revoked_at IS NULL))"));
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.ConsumerApplicationId).HasColumnName("consumer_application_id");
            entity.Property(x => x.ProviderDefinitionId).HasColumnName("provider_definition_id");
            entity.Property(x => x.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            entity.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            entity.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(300).IsRequired();
            entity.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasMaxLength(300).IsRequired();
            entity.Property(x => x.Version).HasColumnName("version").IsConcurrencyToken();
            entity.HasIndex(x => new { x.ConsumerApplicationId, x.ProviderDefinitionId })
                .IsUnique()
                .HasFilter("\"status\" <> 'Revoked'");
            entity.HasAlternateKey(x => new { x.Id, x.ProviderDefinitionId });
            entity.HasOne(x => x.ConsumerApplication).WithMany(x => x.Grants)
                .HasForeignKey(x => x.ConsumerApplicationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Provider).WithMany(x => x.Grants)
                .HasForeignKey(x => x.ProviderDefinitionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ApplicationProviderGrantCapabilityEntity>(entity =>
        {
            entity.ToTable("application_provider_grant_capabilities");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.GrantId).HasColumnName("grant_id");
            entity.Property(x => x.ProviderDefinitionId).HasColumnName("provider_definition_id");
            entity.Property(x => x.CapabilityKey).HasColumnName("capability_key").HasMaxLength(100).IsRequired();
            entity.HasIndex(x => new { x.GrantId, x.CapabilityKey }).IsUnique();
            entity.HasOne(x => x.Grant).WithMany(x => x.Capabilities)
                .HasForeignKey(x => new { x.GrantId, x.ProviderDefinitionId })
                .HasPrincipalKey(x => new { x.Id, x.ProviderDefinitionId })
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ProviderCapability).WithMany(x => x.GrantCapabilities)
                .HasForeignKey(x => new { x.ProviderDefinitionId, x.CapabilityKey })
                .HasPrincipalKey(x => new { x.ProviderDefinitionId, x.CapabilityKey })
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProviderRegistryAuditEntryEntity>(entity =>
        {
            entity.ToTable("provider_registry_audit_entries");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.OccurredAt).HasColumnName("occurred_at");
            entity.Property(x => x.ActorSubject).HasColumnName("actor_subject").HasMaxLength(300).IsRequired();
            entity.Property(x => x.Action).HasColumnName("action").HasMaxLength(100).IsRequired();
            entity.Property(x => x.TargetType).HasColumnName("target_type").HasMaxLength(100).IsRequired();
            entity.Property(x => x.TargetId).HasColumnName("target_id").HasMaxLength(200).IsRequired();
            entity.Property(x => x.CorrelationId).HasColumnName("correlation_id").HasMaxLength(100);
            entity.Property(x => x.ChangesJson).HasColumnName("changes_json").HasColumnType("jsonb").IsRequired();
            entity.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(1000);
            entity.HasIndex(x => x.OccurredAt);
            entity.HasIndex(x => new { x.TargetType, x.TargetId, x.OccurredAt });
        });
    }
}
