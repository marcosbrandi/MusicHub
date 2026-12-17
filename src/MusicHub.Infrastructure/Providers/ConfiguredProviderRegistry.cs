using Microsoft.Extensions.Options;
using MusicHub.Application.Discovery;
using MusicHub.Application.Providers;
using MusicHub.Contracts.Providers;

namespace MusicHub.Infrastructure.Providers;

public sealed class ConfiguredProviderRegistry(
    IOptionsMonitor<ProviderRegistryOptions> options) : IProviderRegistry, IConsumerProviderAccess
{
    public Task<IReadOnlyList<ProviderSummary>> GetAvailableProvidersAsync(
        string consumerId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var configuration = options.CurrentValue;
        var grants = GetGrantedCapabilities(configuration, consumerId);
        var providers = configuration.Providers
            .Where(provider => provider.IsEnabled && grants.ContainsKey(provider.Key))
            .Select(provider => new
            {
                Definition = provider,
                Capabilities = provider.Capabilities
                    .Where(capability => grants[provider.Key].Contains(capability))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Order(StringComparer.OrdinalIgnoreCase)
                    .ToArray()
            })
            .Where(entry => entry.Capabilities.Length > 0)
            .OrderBy(entry => entry.Definition.DisplayName, StringComparer.OrdinalIgnoreCase)
            .Select(entry => new ProviderSummary(
                entry.Definition.Key,
                entry.Definition.DisplayName,
                Uri.TryCreate(entry.Definition.Website, UriKind.Absolute, out var website) &&
                    website.Scheme == Uri.UriSchemeHttps ? website : null,
                entry.Capabilities))
            .ToArray();

        return Task.FromResult<IReadOnlyList<ProviderSummary>>(providers);
    }

    public Task<IReadOnlySet<string>> GetEnabledProviderKeysAsync(
        string consumerId, string capability, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var configuration = options.CurrentValue;
        var grants = GetGrantedCapabilities(configuration, consumerId);
        var keys = configuration.Providers
            .Where(provider => provider.IsEnabled &&
                provider.Capabilities.Contains(capability, StringComparer.OrdinalIgnoreCase) &&
                grants.TryGetValue(provider.Key, out var grantedCapabilities) &&
                grantedCapabilities.Contains(capability))
            .Select(provider => provider.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return Task.FromResult<IReadOnlySet<string>>(keys);
    }

    private static Dictionary<string, HashSet<string>> GetGrantedCapabilities(
        ProviderRegistryOptions configuration, string consumerId) =>
        configuration.ApplicationGrants
            .Where(grant => string.Equals(grant.ConsumerId, consumerId, StringComparison.Ordinal))
            .SelectMany(grant => grant.Providers)
            .GroupBy(grant => grant.ProviderKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.SelectMany(grant => grant.Capabilities)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase),
                StringComparer.OrdinalIgnoreCase);
}
