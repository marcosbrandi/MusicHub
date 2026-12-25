# Provider Registry — Initial Configuration and Grant Model

**Status:** Implemented foundation on `design/provider-registry-foundation`; configuration-backed, not yet an administrative CRUD subsystem.  
**Date:** 2026-12-17

## Purpose

The Provider Registry is MusicHub's single source for provider definitions, global enablement, declared capabilities and application-specific grants. Discovery must consult this registry rather than maintain its own independent provider allowlist.

## Core concepts

- **Provider definition:** stable key, display name, optional HTTPS website, global enabled flag and declared capabilities.
- **Capability:** an operation a provider adapter implements. Initial keys are `artists.search`, `releases.search` and `tracks.search`.
- **Application grant:** explicit permission for one authenticated consumer application to use a provider with a selected subset of that provider's declared capabilities.
- **Effective availability:** intersection of global provider enablement, the provider's declared capabilities, the application's capability grant and a registered adapter that implements the corresponding Application operation contract.

Application identity must come from a trusted authenticated principal. A caller-supplied consumer ID or provider grant is never authoritative. Discovery endpoints use the shared `ConsumerIdentity.GetConsumerId` helper to derive that identity consistently.

## Initial configuration source

The first implementation uses the `ProviderRegistry` configuration section in the API's appsettings/environment configuration. The default checked-in configuration is empty:

```json
{
  "ProviderRegistry": {
    "Providers": [
      {
        "Key": "example-catalog",
        "DisplayName": "Example Catalog",
        "Website": "https://catalog.example",
        "IsEnabled": true,
        "Capabilities": ["releases.search", "artists.search"]
      }
    ],
    "ApplicationGrants": [
      {
        "ConsumerId": "registered-consumer-client-id",
        "Providers": [
          {
            "ProviderKey": "example-catalog",
            "Capabilities": ["releases.search"]
          }
        ]
      }
    ]
  }
}
```

The API binds this configuration through options monitoring, so supported configuration reloads are reflected without recompiling the application. Startup validation rejects null or malformed configuration collections, duplicate provider keys, malformed keys, unknown capabilities, non-HTTPS websites, website URLs containing embedded credentials, duplicate application grants, unknown provider references and grants for capabilities the provider did not declare.

No provider is enabled or granted by default. The public repository contains no real provider registration, application identifier or credential.

## API

`GET /api/v1/providers` returns only globally enabled providers and capabilities granted to the authenticated consumer for which a matching executable Application adapter is registered. It does not reveal providers that are unknown, disabled, ungranted or not executable in the running instance.

The Release search use case consumes the same registered adapter collection and requests the `releases.search` capability from the grant source. For this implemented operation, only an `IReleaseSearchProvider` registration contributes `releases.search` to effective availability; a generic `IProviderCapabilityAdapter` declaration alone is insufficient. Future capabilities must be connected to their corresponding executable Application provider contract before they can be advertised. An explicitly requested provider outside the effective set receives the existing generic `403 provider_not_available` response.

## Security and scope boundaries

- The registry stores metadata and access grants only; it does not store secrets, access tokens, arbitrary API endpoints or raw provider payloads.
- Provider API credentials and user-delegated connections remain separate capabilities and are not implemented here.
- The current consumer authentication handler remains closed by default until a reviewed Auth-Gateway consumer identity contract is available.
- Runtime adapters implement `IProviderCapabilityAdapter` and are registered once through that service contract. Release-search adapters also implement `IReleaseSearchProvider`; both the registry and Release search handler consume the same adapter collection. Configured declarations without a matching executable adapter are omitted from the catalog and denied by the capability-scoped access query. Release-search adapter keys must be unique, ignoring case. The catalog and search handler use the same index and reject duplicate keys as an invalid runtime registration rather than advertising an ambiguous provider.
- Provider definitions and grants are configuration-managed in this first slice. Administrative create/update/disable operations, PostgreSQL persistence, audit history and a MudBlazor management UI are deferred; they require a reviewed persistence and administrative authorization model.
- Do not use the existing Auth-Gateway OIDC identity-provider registry as the MusicHub music-provider registry. Do not modify Auth-Gateway as part of this work.

## Next evolution

After the consumer identity contract and persistence boundary are reviewed, the configuration-backed store can be replaced behind the existing Application interfaces with a PostgreSQL-backed provider registry and administrative management workflow. Public Discovery contracts should remain independent of that storage change.
