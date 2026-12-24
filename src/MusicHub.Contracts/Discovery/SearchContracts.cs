namespace MusicHub.Contracts.Discovery;

public enum ProviderSearchStatus
{
    Succeeded,
    Unsupported,
    RateLimited,
    TemporarilyUnavailable,
    Failed
}

public sealed record ProviderReference(string Key, string DisplayName);
public sealed record ProviderError(string Code, string Message, int? RetryAfterSeconds = null);
public sealed record ArtworkImage(Uri Url, int? Width = null, int? Height = null);
public sealed record ProviderArtistCredit(string ExternalId, string Name, Uri? Url = null);
public sealed record ProviderReleaseReference(string ExternalId, string Name, DateOnly? ReleaseDate = null, Uri? Url = null);

public sealed record ProviderSearchResult<T>(
    ProviderReference Provider,
    IReadOnlyList<T> Items,
    ProviderSearchStatus Status,
    string? ContinuationToken = null,
    bool HasMore = false,
    ProviderError? Error = null);

public sealed record ReleaseSearchContext(
    string? ArtistName = null,
    int? ReleaseYear = null,
    string? CountryCode = null,
    string? Label = null,
    string? CatalogNumber = null);

public sealed record ReleaseSearchRequest(
    string? Query = null,
    IReadOnlyList<string>? Providers = null,
    int? PageSize = null,
    IReadOnlyDictionary<string, string>? ContinuationTokens = null,
    ReleaseSearchContext? Context = null);

public sealed record ArtistSearchContext(string? CountryCode = null, string? Genre = null);
public sealed record ArtistSearchRequest(
    string? Query = null,
    IReadOnlyList<string>? Providers = null,
    int? PageSize = null,
    IReadOnlyDictionary<string, string>? ContinuationTokens = null,
    ArtistSearchContext? Context = null);

public sealed record TrackSearchContext(
    string? ArtistName = null,
    string? ReleaseName = null,
    int? TrackNumber = null,
    int? DurationMs = null,
    string? Isrc = null);
public sealed record TrackSearchRequest(
    string? Query = null,
    IReadOnlyList<string>? Providers = null,
    int? PageSize = null,
    IReadOnlyDictionary<string, string>? ContinuationTokens = null,
    TrackSearchContext? Context = null);

public sealed record ArtistSearchResult(
    string ExternalId, string Name, string? SortName = null, string? ArtistType = null,
    string? CountryCode = null, string? Disambiguation = null,
    IReadOnlyList<string>? Genres = null, Uri? Url = null,
    IReadOnlyList<ArtworkImage>? Images = null);

public sealed record ReleaseSearchResult(
    string ExternalId, string Name, string? ReleaseType = null, DateOnly? ReleaseDate = null,
    int? TotalTracks = null, string? CountryCode = null, string? Label = null,
    string? CatalogNumber = null, string? Barcode = null,
    IReadOnlyList<ProviderArtistCredit>? Artists = null, Uri? Url = null,
    IReadOnlyList<ArtworkImage>? Images = null);

public sealed record TrackSearchResult(
    string ExternalId, string Name, int? DurationMs = null, int? TrackNumber = null,
    int? DiscNumber = null, string? Isrc = null, bool? Explicit = null,
    IReadOnlyList<ProviderArtistCredit>? Artists = null,
    ProviderReleaseReference? Release = null, Uri? Url = null,
    IReadOnlyList<ArtworkImage>? Images = null);

public sealed record DiscoverySearchResponse<T>(
    IReadOnlyList<ProviderSearchResult<T>> Results,
    string CorrelationId);
