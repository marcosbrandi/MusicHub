namespace MusicHub.Infrastructure.Providers;

public static class ProviderRegistryOptionsValidator
{
    private static readonly HashSet<string> SupportedCapabilities =
    [
        "artists.search",
        "releases.search",
        "tracks.search"
    ];

    public static bool IsValid(ProviderRegistryOptions options)
    {
        var providerKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var provider in options.Providers)
        {
            if (string.IsNullOrWhiteSpace(provider.Key) ||
                provider.Key.Any(character => !(char.IsAsciiLetterOrDigit(character) || character == '-')) ||
                string.IsNullOrWhiteSpace(provider.DisplayName) ||
                !providerKeys.Add(provider.Key) ||
                provider.Capabilities.Count == 0 ||
                provider.Capabilities.Any(capability => !SupportedCapabilities.Contains(capability)))
                return false;

            if (!string.IsNullOrWhiteSpace(provider.Website) &&
                (!Uri.TryCreate(provider.Website, UriKind.Absolute, out var website) ||
                 website.Scheme != Uri.UriSchemeHttps))
                return false;
        }

        var grantKeys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var grant in options.ApplicationGrants)
        {
            if (string.IsNullOrWhiteSpace(grant.ConsumerId) ||
                !grantKeys.Add(grant.ConsumerId) ||
                grant.ProviderKeys.Count != grant.ProviderKeys.Distinct(StringComparer.OrdinalIgnoreCase).Count() ||
                grant.ProviderKeys.Any(key => !providerKeys.Contains(key)))
                return false;
        }

        return true;
    }
}
