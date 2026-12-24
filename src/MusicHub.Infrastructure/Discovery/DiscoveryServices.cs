using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using MusicHub.Application.Discovery;

namespace MusicHub.Infrastructure.Discovery;

public sealed class DenyAllConsumerProviderAccess : IConsumerProviderAccess
{
    public Task<IReadOnlySet<string>> GetEnabledProviderKeysAsync(string consumerId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlySet<string>>(new HashSet<string>(StringComparer.OrdinalIgnoreCase));
}

public sealed class DataProtectionContinuationTokenProtector(IDataProtectionProvider provider)
    : IContinuationTokenProtector
{
    private readonly IDataProtector _protector = provider.CreateProtector("MusicHub.Discovery.Continuation.v1");

    private sealed record TokenPayload(string ConsumerId, string Operation, string Fingerprint,
        string ProviderKey, string ProviderToken, DateTimeOffset ExpiresAt);

    public string Protect(string consumerId, string operation, string searchFingerprint,
        string providerKey, string providerToken, DateTimeOffset expiresAt)
    {
        var payload = new TokenPayload(consumerId, operation, searchFingerprint, providerKey, providerToken, expiresAt);
        return _protector.Protect(JsonSerializer.Serialize(payload));
    }

    public bool TryUnprotect(string token, string consumerId, string operation,
        string searchFingerprint, string providerKey, out string providerToken)
    {
        providerToken = string.Empty;
        try
        {
            var json = _protector.Unprotect(token);
            var payload = JsonSerializer.Deserialize<TokenPayload>(json);
            if (payload is null || payload.ExpiresAt <= DateTimeOffset.UtcNow ||
                payload.ConsumerId != consumerId || payload.Operation != operation ||
                payload.Fingerprint != searchFingerprint ||
                !string.Equals(payload.ProviderKey, providerKey, StringComparison.OrdinalIgnoreCase))
                return false;
            providerToken = payload.ProviderToken;
            return true;
        }
        catch (CryptographicException) { return false; }
        catch (FormatException) { return false; }
        catch (JsonException) { return false; }
    }
}
