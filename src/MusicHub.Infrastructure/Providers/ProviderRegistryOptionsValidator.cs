using MusicHub.Application.Providers;

namespace MusicHub.Infrastructure.Providers;

public static class ProviderRegistryOptionsValidator
{
    private static readonly HashSet<string> SupportedCapabilities =
    [
        ProviderCapabilities.ArtistSearch,
        ProviderCapabilities.ReleaseSearch,
        ProviderCapabilities.TrackSearch
    ];

    public static bool IsValid(ProviderRegistryOptions options)
    {
        var providers = new Dictionary<string, ProviderDefinitionOptions>(StringComparer.OrdinalIgnoreCase);
        foreach (var provider in options.Providers)
        {
            if (string.IsNullOrWhiteSpace(provider.Key) ||
                provider.Key.Any(character => !(char.IsAsciiLetterOrDigit(character) || character == '-')) ||
                string.IsNullOrWhiteSpace(provider.DisplayName) ||
                !providers.TryAdd(provider.Key, provider) ||
                provider.Capabilities.Count == 0 ||
                provider.Capabilities.Count != provider.Capabilities.Distinct(StringComparer.OrdinalIgnoreCase).Count() ||
                provider.Capabilities.Any(capability => !SupportedCapabilities.Contains(capability)))
                return false;

            if (!string.IsNullOrWhiteSpace(provider.Website) &&
                (!Uri.TryCreate(provider.Website, UriKind.Absolute, out var website) ||
                 website.Scheme != Uri.UriSchemeHttps))
                return false;
        }

        var consumerIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var grant in options.ApplicationGrants)
        {
            if (string.IsNullOrWhiteSpace(grant.ConsumerId) ||
                !consumerIds.Add(grant.ConsumerId))
                return false;

            var grantedProviders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var providerGrant in grant.Providers)
            {
                if (!grantedProviders.Add(providerGrant.ProviderKey) ||
                    !providers.TryGetValue(providerGrant.ProviderKey, out var definition) ||
                    providerGrant.Capabilities.Count == 0 ||
                    providerGrant.Capabilities.Count != providerGrant.Capabilities.Distinct(StringComparer.OrdinalIgnoreCase).Count() ||
                    providerGrant.Capabilities.Any(capability =>
                        !SupportedCapabilities.Contains(capability) ||
                        !definition.Capabilities.Contains(capability, StringComparer.OrdinalIgnoreCase)))
                    return false;
            }
        }

        return true;
    }
}
