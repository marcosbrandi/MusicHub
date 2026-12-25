using Xunit;
using MusicHub.Application.Discovery;
using MusicHub.Contracts.Discovery;
using MusicHub.Application.Providers;

namespace MusicHub.Application.Tests;

public sealed class ReleaseSearchTests
{
    [Fact]
    public void RejectsDuplicateReleaseAdapterKeysIgnoringCase()
    {
        var first = new FakeProvider(new("catalog", "First"));
        var second = new FakeProvider(new("CATALOG", "Second"));

        var error = Assert.Throws<InvalidOperationException>(() =>
            ReleaseSearchProviderIndex.Create([first, second]));

        Assert.Contains("Duplicate release search adapter key", error.Message);
    }

    [Fact]
    public async Task ReturnsEmptyResultsWhenConsumerHasNoEligibleProviders()
    {
        var handler = CreateHandler([], []);
        var response = await handler.HandleAsync(new ReleaseSearchRequest(Query: "The Wall"),
            "consumer-1", "correlation-1", CancellationToken.None);

        Assert.Empty(response.Results);
        Assert.Equal("correlation-1", response.CorrelationId);
    }

    [Fact]
    public async Task ReturnsProviderGroupedSuccessfulResults()
    {
        var provider = new FakeProvider(new("catalog", "Test Catalog"),
            new(new("catalog", "Test Catalog"),
                [new("release-1", "The Wall", "album")], ProviderSearchStatus.Succeeded));
        var handler = CreateHandler([provider], ["catalog"]);

        var response = await handler.HandleAsync(new ReleaseSearchRequest(Query: "The Wall"),
            "consumer-1", "correlation-2", CancellationToken.None);

        var result = Assert.Single(response.Results);
        Assert.Equal(ProviderSearchStatus.Succeeded, result.Status);
        Assert.Equal("release-1", Assert.Single(result.Items).ExternalId);
    }

    [Fact]
    public async Task ConvertsProviderTimeoutToProviderLevelOutcome()
    {
        var provider = new FakeProvider(new("catalog", "Test Catalog"), throwTimeout: true);
        var handler = CreateHandler([provider], ["catalog"]);

        var response = await handler.HandleAsync(new ReleaseSearchRequest(Query: "The Wall"),
            "consumer-1", "correlation-3", CancellationToken.None);

        var result = Assert.Single(response.Results);
        Assert.Equal(ProviderSearchStatus.TemporarilyUnavailable, result.Status);
        Assert.Equal("provider_unavailable", result.Error?.Code);
    }

    [Fact]
    public async Task ConvertsProviderOperationCancellationToTemporaryUnavailableWhenRequestWasNotCancelled()
    {
        var provider = new FakeProvider(new("catalog", "Test Catalog"), throwOperationCanceled: true);
        var handler = CreateHandler([provider], ["catalog"]);

        var response = await handler.HandleAsync(new ReleaseSearchRequest(Query: "The Wall"),
            "consumer-1", "correlation-timeout", CancellationToken.None);

        var result = Assert.Single(response.Results);
        Assert.Equal(ProviderSearchStatus.TemporarilyUnavailable, result.Status);
        Assert.Equal("provider_unavailable", result.Error?.Code);
    }

    [Fact]
    public async Task PropagatesOperationCancellationWhenCallerCancelsRequest()
    {
        var provider = new FakeProvider(new("catalog", "Test Catalog"), throwOperationCanceled: true);
        var handler = CreateHandler([provider], ["catalog"]);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            handler.HandleAsync(new ReleaseSearchRequest(Query: "The Wall"),
                "consumer-1", "correlation-cancelled", cancellation.Token));
    }

    [Fact]
    public async Task IssuesContinuationOnlyWhenProviderReportsMoreAndSuppliesToken()
    {
        var provider = new FakeProvider(new("catalog", "Test Catalog"),
            new(new("catalog", "Test Catalog"), [], ProviderSearchStatus.Succeeded,
                ContinuationToken: "provider-cursor", HasMore: true));
        var handler = CreateHandler([provider], ["catalog"]);

        var response = await handler.HandleAsync(new ReleaseSearchRequest(Query: "The Wall"),
            "consumer-1", "correlation-page", CancellationToken.None);

        var result = Assert.Single(response.Results);
        Assert.True(result.HasMore);
        Assert.Equal("provider-cursor", result.ContinuationToken);
    }

    [Fact]
    public async Task ContinuesOnlyProvidersThatHaveContinuationTokens()
    {
        var spotify = new FakeProvider(new("spotify", "Spotify"),
            new(new("spotify", "Spotify"), [], ProviderSearchStatus.Succeeded,
                ContinuationToken: "spotify-cursor", HasMore: true));
        var deezer = new FakeProvider(new("deezer", "Deezer"),
            new(new("deezer", "Deezer"), [], ProviderSearchStatus.Succeeded,
                ContinuationToken: null, HasMore: false));
        var handler = CreateHandler([spotify, deezer], ["spotify", "deezer"]);

        var firstPage = await handler.HandleAsync(new ReleaseSearchRequest(Query: "The Wall",
                ContinuationTokens: new Dictionary<string, string>()),
            "consumer-1", "correlation-first-page", CancellationToken.None);

        Assert.Equal(2, firstPage.Results.Count);
        var spotifyContinuation = Assert.Single(firstPage.Results,
            result => result.Provider.Key == "spotify").ContinuationToken;
        Assert.False(Assert.Single(firstPage.Results,
            result => result.Provider.Key == "deezer").HasMore);
        Assert.NotNull(spotifyContinuation);

        var secondPage = await handler.HandleAsync(
            new ReleaseSearchRequest(Query: "The Wall",
                ContinuationTokens: new Dictionary<string, string> { ["spotify"] = spotifyContinuation }),
            "consumer-1", "correlation-second-page", CancellationToken.None);

        var continuedResult = Assert.Single(secondPage.Results);
        Assert.Equal("spotify", continuedResult.Provider.Key);
        Assert.Equal(2, spotify.CallCount);
        Assert.Equal(1, deezer.CallCount);
    }

    [Fact]
    public async Task DoesNotIssueContinuationWhenProviderReportsNoMoreEvenIfCursorExists()
    {
        var provider = new FakeProvider(new("catalog", "Test Catalog"),
            new(new("catalog", "Test Catalog"), [], ProviderSearchStatus.Succeeded,
                ContinuationToken: "stale-cursor", HasMore: false));
        var handler = CreateHandler([provider], ["catalog"]);

        var response = await handler.HandleAsync(new ReleaseSearchRequest(Query: "The Wall"),
            "consumer-1", "correlation-last-page", CancellationToken.None);

        var result = Assert.Single(response.Results);
        Assert.False(result.HasMore);
        Assert.Null(result.ContinuationToken);
    }

    [Fact]
    public async Task DoesNotClaimMoreWhenProviderHasNoContinuationCursor()
    {
        var provider = new FakeProvider(new("catalog", "Test Catalog"),
            new(new("catalog", "Test Catalog"), [], ProviderSearchStatus.Succeeded,
                ContinuationToken: null, HasMore: true));
        var handler = CreateHandler([provider], ["catalog"]);

        var response = await handler.HandleAsync(new ReleaseSearchRequest(Query: "The Wall"),
            "consumer-1", "correlation-no-cursor", CancellationToken.None);

        var result = Assert.Single(response.Results);
        Assert.False(result.HasMore);
        Assert.Null(result.ContinuationToken);
    }

    [Fact]
    public async Task RejectsPageSizeAboveMaximum()
    {
        var handler = CreateHandler([], []);

        var exception = await Assert.ThrowsAsync<InvalidDiscoveryRequestException>(() =>
            handler.HandleAsync(new ReleaseSearchRequest(Query: "The Wall", PageSize: 51),
                "consumer-1", "correlation-4", CancellationToken.None));

        Assert.Equal("invalid_page_size", exception.Code);
    }

    [Fact]
    public async Task RejectsExplicitProviderOutsideConsumerGrant()
    {
        var handler = CreateHandler([], []);

        await Assert.ThrowsAsync<ProviderNotAvailableException>(() =>
            handler.HandleAsync(new ReleaseSearchRequest(Query: "The Wall", Providers: ["unknown"]),
                "consumer-1", "correlation-5", CancellationToken.None));
    }

    private static SearchReleasesHandler CreateHandler(
        IEnumerable<IReleaseSearchProvider> providers, IEnumerable<string> enabled) =>
        new(providers.Cast<IProviderCapabilityAdapter>(), new FakeAccess(enabled), new FakeTokenProtector());

    private sealed class FakeAccess(IEnumerable<string> enabled) : IConsumerProviderAccess
    {
        public Task<IReadOnlySet<string>> GetEnabledProviderKeysAsync(
            string consumerId, string capability, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlySet<string>>(new HashSet<string>(enabled, StringComparer.OrdinalIgnoreCase));
    }

    private sealed class FakeTokenProtector : IContinuationTokenProtector
    {
        public string Protect(string consumerId, string operation, string searchFingerprint,
            string providerKey, string providerToken, DateTimeOffset expiresAt) => providerToken;

        public bool TryUnprotect(string token, string consumerId, string operation,
            string searchFingerprint, string providerKey, out string providerToken)
        {
            providerToken = token;
            return true;
        }
    }

    private sealed class FakeProvider(
        ProviderReference provider,
        ProviderSearchResult<ReleaseSearchResult>? result = null,
        bool throwTimeout = false,
        bool throwOperationCanceled = false) : IReleaseSearchProvider
    {
        public ProviderReference Provider { get; } = provider;
        public int CallCount { get; private set; }

        public Task<ProviderSearchResult<ReleaseSearchResult>> SearchAsync(
            ReleaseProviderSearchRequest request, CancellationToken cancellationToken)
        {
            CallCount++;
            if (throwTimeout) throw new TimeoutException();
            if (throwOperationCanceled) throw new OperationCanceledException("Provider timed out.");
            return Task.FromResult(result ?? new ProviderSearchResult<ReleaseSearchResult>(
                Provider, [], ProviderSearchStatus.Succeeded));
        }
    }
}
