using MusicHub.Contracts.Discovery;
using MusicHub.Application.Providers;

namespace MusicHub.Application.Discovery;

public sealed record ReleaseProviderSearchRequest(
    string? Query,
    int PageSize,
    ReleaseSearchContext? Context,
    string? ContinuationToken);

public interface IReleaseSearchProvider : IProviderCapabilityAdapter
{
    ProviderReference Provider { get; }

    string IProviderCapabilityAdapter.ProviderKey => Provider.Key;
    IReadOnlySet<string> IProviderCapabilityAdapter.Capabilities => ProviderCapabilities.ReleaseSearchOnly;

    Task<ProviderSearchResult<ReleaseSearchResult>> SearchAsync(
        ReleaseProviderSearchRequest request, CancellationToken cancellationToken);
}

public static class ReleaseSearchProviderIndex
{
    public static IReadOnlyDictionary<string, IReleaseSearchProvider> Create(
        IEnumerable<IProviderCapabilityAdapter> adapters)
    {
        var providers = new Dictionary<string, IReleaseSearchProvider>(StringComparer.OrdinalIgnoreCase);
        foreach (var provider in adapters.OfType<IReleaseSearchProvider>())
        {
            if (!providers.TryAdd(provider.Provider.Key, provider))
                throw new InvalidOperationException($"Duplicate release search adapter key: {provider.Provider.Key}.");
        }

        return providers;
    }
}

public interface IConsumerProviderAccess
{
    Task<IReadOnlySet<string>> GetEnabledProviderKeysAsync(
        string consumerId, string capability, CancellationToken cancellationToken);
}

public interface IContinuationTokenProtector
{
    string Protect(string consumerId, string operation, string searchFingerprint,
        string providerKey, string providerToken, DateTimeOffset expiresAt);
    bool TryUnprotect(string token, string consumerId, string operation,
        string searchFingerprint, string providerKey, out string providerToken);
}

public sealed class ProviderNotAvailableException : Exception { }

public sealed class InvalidDiscoveryRequestException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

public sealed class SearchReleasesHandler(
    IEnumerable<IProviderCapabilityAdapter> adapters,
    IConsumerProviderAccess access,
    IContinuationTokenProtector tokenProtector)
{
    public const int DefaultPageSize = 20;
    public const int MaximumPageSize = 50;
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(15);

    public async Task<DiscoverySearchResponse<ReleaseSearchResult>> HandleAsync(
        ReleaseSearchRequest request, string consumerId, string correlationId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(consumerId))
            throw new InvalidDiscoveryRequestException("consumer_identity_missing", "Consumer identity is required.");

        var query = string.IsNullOrWhiteSpace(request.Query) ? null : request.Query.Trim();
        var context = request.Context is null ? null : request.Context with
        {
            ArtistName = string.IsNullOrWhiteSpace(request.Context.ArtistName) ? null : request.Context.ArtistName.Trim(),
            CountryCode = string.IsNullOrWhiteSpace(request.Context.CountryCode) ? null : request.Context.CountryCode.Trim().ToUpperInvariant(),
            Label = string.IsNullOrWhiteSpace(request.Context.Label) ? null : request.Context.Label.Trim(),
            CatalogNumber = string.IsNullOrWhiteSpace(request.Context.CatalogNumber) ? null : request.Context.CatalogNumber.Trim()
        };
        if (query is null && (context is null ||
            (string.IsNullOrWhiteSpace(context.ArtistName) && context.ReleaseYear is null &&
             string.IsNullOrWhiteSpace(context.CountryCode) && string.IsNullOrWhiteSpace(context.Label) &&
             string.IsNullOrWhiteSpace(context.CatalogNumber))))
            throw new InvalidDiscoveryRequestException("search_criteria_required", "A query or meaningful release context is required.");
        if (context?.ReleaseYear is < 1000 or > 9999)
            throw new InvalidDiscoveryRequestException("invalid_release_year", "Release year must be between 1000 and 9999.");
        if (context?.CountryCode is { Length: > 0 } country && (country.Length != 2 || country.Any(c => !char.IsAsciiLetter(c))))
            throw new InvalidDiscoveryRequestException("invalid_country_code", "Country code must contain two ASCII letters.");

        var pageSize = request.PageSize ?? DefaultPageSize;
        if (pageSize is < 1 or > MaximumPageSize)
            throw new InvalidDiscoveryRequestException("invalid_page_size", $"Page size must be between 1 and {MaximumPageSize}.");

        var allProviders = ReleaseSearchProviderIndex.Create(adapters);
        var grantedKeys = await access.GetEnabledProviderKeysAsync(consumerId, MusicHub.Application.Providers.ProviderCapabilities.ReleaseSearch, cancellationToken);
        var enabledKeys = new HashSet<string>(grantedKeys, StringComparer.OrdinalIgnoreCase);
        var effectiveKeys = enabledKeys.Where(allProviders.ContainsKey).Order(StringComparer.OrdinalIgnoreCase).ToArray();

        if (request.Providers is { Count: > 0 })
        {
            var requested = request.Providers.Select(p => p?.Trim() ?? string.Empty).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            if (requested.Any(p => string.IsNullOrWhiteSpace(p) || !enabledKeys.Contains(p) || !allProviders.ContainsKey(p)))
                throw new ProviderNotAvailableException();
            effectiveKeys = requested.Order(StringComparer.OrdinalIgnoreCase).ToArray();
        }

        var fingerprint = CreateFingerprint(query, context, pageSize, effectiveKeys);
        if (request.ContinuationTokens is not null)
        {
            foreach (var pair in request.ContinuationTokens)
            {
                if (string.IsNullOrEmpty(pair.Value) || pair.Value.Length > 4096 || !effectiveKeys.Contains(pair.Key, StringComparer.OrdinalIgnoreCase) ||
                    !tokenProtector.TryUnprotect(pair.Value, consumerId, "releases.search", fingerprint, pair.Key, out _))
                    throw new InvalidDiscoveryRequestException("invalid_continuation_token", "Continuation token is invalid or expired.");
            }
        }

        var providersToSearch = request.ContinuationTokens is { Count: > 0 }
            ? effectiveKeys.Where(key => request.ContinuationTokens.Keys.Any(tokenKey =>
                string.Equals(tokenKey, key, StringComparison.OrdinalIgnoreCase))).ToArray()
            : effectiveKeys;

        var results = new List<ProviderSearchResult<ReleaseSearchResult>>();
        foreach (var key in providersToSearch)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var provider = allProviders[key];
            string? protectedToken = null;
            if (request.ContinuationTokens is not null)
            {
                var tokenEntry = request.ContinuationTokens.FirstOrDefault(pair =>
                    string.Equals(pair.Key, key, StringComparison.OrdinalIgnoreCase));
                protectedToken = tokenEntry.Value;
            }
            string? providerToken = null;
            if (protectedToken is not null &&
                !tokenProtector.TryUnprotect(protectedToken, consumerId, "releases.search", fingerprint, key, out providerToken))
                throw new InvalidDiscoveryRequestException("invalid_continuation_token", "Continuation token is invalid or expired.");

            ProviderSearchResult<ReleaseSearchResult> result;
            try
            {
                result = await provider.SearchAsync(
                    new ReleaseProviderSearchRequest(query, pageSize, context, providerToken), cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
            catch (OperationCanceledException)
            {
                result = new(provider.Provider, [], ProviderSearchStatus.TemporarilyUnavailable,
                    Error: new("provider_timeout", "The provider did not respond in time."));
            }
            catch (TimeoutException)
            {
                result = new(provider.Provider, [], ProviderSearchStatus.TemporarilyUnavailable,
                    Error: new("provider_timeout", "The provider did not respond in time."));
            }
            catch (HttpRequestException)
            {
                result = new(provider.Provider, [], ProviderSearchStatus.TemporarilyUnavailable,
                    Error: new("provider_unavailable", "The provider is temporarily unavailable."));
            }
            catch
            {
                result = new(provider.Provider, [], ProviderSearchStatus.Failed,
                    Error: new("provider_error", "The provider could not complete the search."));
            }

            var canContinue = result.Status == ProviderSearchStatus.Succeeded &&
                result.HasMore && !string.IsNullOrWhiteSpace(result.ContinuationToken);
            var continuation = !canContinue ? null :
                tokenProtector.Protect(consumerId, "releases.search", fingerprint, key,
                    result.ContinuationToken!, DateTimeOffset.UtcNow.Add(TokenLifetime));
            results.Add(result with
            {
                Provider = provider.Provider,
                Status = Enum.IsDefined(result.Status) ? result.Status : ProviderSearchStatus.Failed,
                Error = SanitizeError(result.Status, result.Error),
                ContinuationToken = continuation,
                HasMore = canContinue && continuation is not null,
                Items = result.Items ?? []
            });
        }

        return new(results, correlationId);
    }

    private static ProviderError? SanitizeError(ProviderSearchStatus status, ProviderError? error)
    {
        if (status == ProviderSearchStatus.Succeeded || status == ProviderSearchStatus.Unsupported)
            return null;

        var code = status switch
        {
            ProviderSearchStatus.RateLimited => "provider_rate_limited",
            ProviderSearchStatus.TemporarilyUnavailable => "provider_unavailable",
            _ => "provider_error"
        };
        var message = status switch
        {
            ProviderSearchStatus.RateLimited => "The provider rate limit was reached.",
            ProviderSearchStatus.TemporarilyUnavailable => "The provider is temporarily unavailable.",
            _ => "The provider could not complete the search."
        };
        var retryAfter = error?.RetryAfterSeconds is >= 0 and <= 3600 ? error.RetryAfterSeconds : null;
        return new ProviderError(code, message, retryAfter);
    }

    private static string CreateFingerprint(string? query, ReleaseSearchContext? context,
        int pageSize, IReadOnlyList<string> providers)
    {
        var canonical = System.Text.Json.JsonSerializer.Serialize(new
        {
            Query = query?.ToUpperInvariant(),
            Context = context,
            PageSize = pageSize,
            Providers = providers.Order(StringComparer.OrdinalIgnoreCase).ToArray()
        });
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(canonical)));
    }
}
