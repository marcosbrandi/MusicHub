namespace MusicHub.Infrastructure.Persistence;

public enum ApplicationProviderGrantStatus
{
    Enabled,
    Disabled,
    Revoked
}

public sealed class ProviderDefinitionEntity
{
    public Guid Id { get; set; }
    public string ProviderKey { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Website { get; set; }
    public bool IsEnabled { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string UpdatedBy { get; set; } = string.Empty;
    public long Version { get; set; }
    public List<ProviderCapabilityEntity> Capabilities { get; set; } = [];
    public List<ApplicationProviderGrantEntity> Grants { get; set; } = [];
}

public sealed class ProviderCapabilityEntity
{
    public Guid Id { get; set; }
    public Guid ProviderDefinitionId { get; set; }
    public string CapabilityKey { get; set; } = string.Empty;
    public ProviderDefinitionEntity Provider { get; set; } = null!;
    public List<ApplicationProviderGrantCapabilityEntity> GrantCapabilities { get; set; } = [];
}

public sealed class ConsumerApplicationEntity
{
    public Guid Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public long Version { get; set; }
    public List<ConsumerApplicationIdentityBindingEntity> IdentityBindings { get; set; } = [];
    public List<ApplicationProviderGrantEntity> Grants { get; set; } = [];
}

public sealed class ConsumerApplicationIdentityBindingEntity
{
    public Guid Id { get; set; }
    public Guid ConsumerApplicationId { get; set; }
    public string IssuerAuthority { get; set; } = string.Empty;
    public string ExternalApplicationIdentifier { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public ConsumerApplicationEntity ConsumerApplication { get; set; } = null!;
}

public sealed class ApplicationProviderGrantEntity
{
    public Guid Id { get; set; }
    public Guid ConsumerApplicationId { get; set; }
    public Guid ProviderDefinitionId { get; set; }
    public ApplicationProviderGrantStatus Status { get; set; } = ApplicationProviderGrantStatus.Enabled;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string UpdatedBy { get; set; } = string.Empty;
    public long Version { get; set; }
    public ConsumerApplicationEntity ConsumerApplication { get; set; } = null!;
    public ProviderDefinitionEntity Provider { get; set; } = null!;
    public List<ApplicationProviderGrantCapabilityEntity> Capabilities { get; set; } = [];
}

public sealed class ApplicationProviderGrantCapabilityEntity
{
    public Guid Id { get; set; }
    public Guid GrantId { get; set; }
    public Guid ProviderDefinitionId { get; set; }
    public string CapabilityKey { get; set; } = string.Empty;
    public ApplicationProviderGrantEntity Grant { get; set; } = null!;
    public ProviderCapabilityEntity ProviderCapability { get; set; } = null!;
}

public sealed class ProviderRegistryAuditEntryEntity
{
    public Guid Id { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public string ActorSubject { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string TargetType { get; set; } = string.Empty;
    public string TargetId { get; set; } = string.Empty;
    public string? CorrelationId { get; set; }
    public string ChangesJson { get; set; } = "{}";
    public string? Reason { get; set; }
}
