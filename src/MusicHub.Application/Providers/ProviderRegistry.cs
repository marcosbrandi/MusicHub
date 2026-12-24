using System.Collections.Frozen;
using MusicHub.Contracts.Providers;

namespace MusicHub.Application.Providers;

public static class ProviderCapabilities
{
    public const string ArtistSearch = "artists.search";
    public const string ReleaseSearch = "releases.search";
    public const string TrackSearch = "tracks.search";

    public static IReadOnlySet<string> ReleaseSearchOnly { get; } =
        new[] { ReleaseSearch }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
}

public interface IProviderCapabilityAdapter
{
    string ProviderKey { get; }
    IReadOnlySet<string> Capabilities { get; }
}

public interface IProviderRegistry
{
    Task<IReadOnlyList<ProviderSummary>> GetAvailableProvidersAsync(
        string consumerId, CancellationToken cancellationToken);
}
