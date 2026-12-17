using Microsoft.Extensions.Options;
using MusicHub.Application.Discovery;
using MusicHub.Application.Providers;
using MusicHub.Contracts.Providers;

namespace MusicHub.Infrastructure.Providers;

public sealed class ConfiguredProviderRegistry(
    IOptionsMonitor<ProviderRegistryOptions> options) : IProviderRegistry, IConsumerProviderAccess
{
    public Task<IReadOnlyList<ProviderSummary>> GetAvailableProvidersAsync(
        string consumerId, string capability, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var configuration = options.CurrentValue;
        var grantedKeys = GetGrantedKeys(configuration, consumerId);
        var providers = configuration.Providers
            .Where(provider => provider.IsEnabled &&
                grantedKeys.Contains(provider.Key) &&
                provider.Capabilities.Count > 0)
            .OrderBy(provider => provider.DisplayName, StringComparer.OrdinalIgnoreCase)
            .Select(provider => new ProviderSummary(
                provider.Key,
                provider.DisplayName,
                Uri.TryCreate(provider.Website, UriKind.Absolute, out var website) &&
                    website.Scheme == Uri.UriSchemeHttps ? website : null,
                provider.Capabilities.Distinct(StringComparer.OrdinalIgnoreCase)
                    .Order(StringComparer.OrdinalIgnoreCase).ToArray()))
            .ToArray();

        return Task.FromResult<IReadOnlyList<ProviderSummary>>(providers);
    }

    public Task<IReadOnlySet<string>> GetEnabledProviderKeysAsync(
        string consumerId, string capability, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var configuration = options.CurrentValue;
        var grantedKeys = GetGrantedKeys(configuration, consumerId);
        var keys = configuration.Providers
            .Where(provider => provider.IsEnabled &&
                grantedKeys.Contains(provider.Key) &&
                provider.Capabilities.Contains(capability, StringComparer.OrdinalIgnoreCase))
            .Select(provider => provider.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return Task.FromResult<IReadOnlySet<string>>(keys);
    }

    private static HashSet<string> GetGrantedKeys(ProviderRegistryOptions configuration, string consumerId) =>
        configuration.ApplicationGrants
            .Where(grant => string.Equals(grant.ConsumerId, consumerId, StringComparison.Ordinal))
            .SelectMany(grant => grant.ProviderKeys)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
}
