namespace MusicHub.Infrastructure.Providers;

public sealed class ProviderRegistryOptions
{
    public const string SectionName = "ProviderRegistry";

    public List<ProviderDefinitionOptions> Providers { get; set; } = [];
    public List<ApplicationProviderGrantOptions> ApplicationGrants { get; set; } = [];
}

public sealed class ProviderDefinitionOptions
{
    public string Key { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Website { get; set; }
    public bool IsEnabled { get; set; }
    public List<string> Capabilities { get; set; } = [];
}

public sealed class ApplicationProviderGrantOptions
{
    public string ConsumerId { get; set; } = string.Empty;
    public List<string> ProviderKeys { get; set; } = [];
}
