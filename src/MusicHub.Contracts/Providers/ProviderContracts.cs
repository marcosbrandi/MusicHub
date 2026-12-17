namespace MusicHub.Contracts.Providers;

public sealed record ProviderSummary(
    string Key,
    string DisplayName,
    Uri? Website,
    IReadOnlyList<string> Capabilities);

public sealed record ProviderCatalogResponse(
    IReadOnlyList<ProviderSummary> Providers,
    string CorrelationId);
