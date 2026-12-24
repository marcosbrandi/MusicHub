using Microsoft.AspNetCore.DataProtection;
using MusicHub.Infrastructure.Discovery;
using Xunit;

namespace MusicHub.Infrastructure.Tests;

public sealed class ContinuationTokenProtectorTests
{
    private readonly DataProtectionContinuationTokenProtector _protector =
        new(new EphemeralDataProtectionProvider());

    [Fact]
    public void ProtectsAndRestoresProviderContinuationToken()
    {
        var token = Protect("consumer-1", "releases.search", "fingerprint-1", "spotify", "cursor-1");

        var valid = _protector.TryUnprotect(token, "consumer-1", "releases.search",
            "fingerprint-1", "spotify", out var providerToken);

        Assert.True(valid);
        Assert.Equal("cursor-1", providerToken);
    }

    [Fact]
    public void RejectsTamperedContinuationToken()
    {
        var token = Protect("consumer-1", "releases.search", "fingerprint-1", "spotify", "cursor-1");
        var tampered = token[..^1] + (token[^1] == 'A' ? 'B' : 'A');

        var valid = _protector.TryUnprotect(tampered, "consumer-1", "releases.search",
            "fingerprint-1", "spotify", out _);

        Assert.False(valid);
    }

    [Fact]
    public void RejectsExpiredContinuationToken()
    {
        var token = _protector.Protect("consumer-1", "releases.search", "fingerprint-1",
            "spotify", "cursor-1", DateTimeOffset.UtcNow.AddMinutes(-1));

        var valid = _protector.TryUnprotect(token, "consumer-1", "releases.search",
            "fingerprint-1", "spotify", out _);

        Assert.False(valid);
    }

    [Theory]
    [InlineData("other-consumer", "releases.search", "fingerprint-1", "spotify")]
    [InlineData("consumer-1", "artists.search", "fingerprint-1", "spotify")]
    [InlineData("consumer-1", "releases.search", "other-fingerprint", "spotify")]
    [InlineData("consumer-1", "releases.search", "fingerprint-1", "deezer")]
    public void RejectsTokenOutsideItsConsumerOperationQueryOrProviderScope(
        string consumerId, string operation, string fingerprint, string providerKey)
    {
        var token = Protect("consumer-1", "releases.search", "fingerprint-1", "spotify", "cursor-1");

        var valid = _protector.TryUnprotect(token, consumerId, operation,
            fingerprint, providerKey, out _);

        Assert.False(valid);
    }

    [Fact]
    public void KeepsProviderContinuationTokensIndependent()
    {
        var spotifyToken = Protect("consumer-1", "releases.search", "fingerprint-1", "spotify", "spotify-cursor");
        var deezerToken = Protect("consumer-1", "releases.search", "fingerprint-1", "deezer", "deezer-cursor");

        Assert.True(_protector.TryUnprotect(spotifyToken, "consumer-1", "releases.search",
            "fingerprint-1", "spotify", out var spotifyCursor));
        Assert.Equal("spotify-cursor", spotifyCursor);

        Assert.True(_protector.TryUnprotect(deezerToken, "consumer-1", "releases.search",
            "fingerprint-1", "deezer", out var deezerCursor));
        Assert.Equal("deezer-cursor", deezerCursor);

        Assert.False(_protector.TryUnprotect(spotifyToken, "consumer-1", "releases.search",
            "fingerprint-1", "deezer", out _));
        Assert.False(_protector.TryUnprotect(deezerToken, "consumer-1", "releases.search",
            "fingerprint-1", "spotify", out _));
    }

    private string Protect(string consumerId, string operation, string fingerprint,
        string providerKey, string providerToken) =>
        _protector.Protect(consumerId, operation, fingerprint, providerKey,
            providerToken, DateTimeOffset.UtcNow.AddMinutes(15));
}
