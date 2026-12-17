using MusicHub.Contracts.Providers;

namespace MusicHub.Application.Providers;

public static class ProviderCapabilities
{
    public const string ArtistSearch = "artists.search";
    public const string ReleaseSearch = "releases.search";
    public const string TrackSearch = "tracks.search";
}

public interface IProviderRegistry
{
    Task<IReadOnlyList<ProviderSummary>> GetAvailableProvidersAsync(
        string consumerId, CancellationToken cancellationToken);
}
