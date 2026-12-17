# Auth-Gateway Integration Boundary

**Status:** Architectural preparation — proposed integration boundary; no runtime contract or Auth-Gateway capability is assumed.  
**Date:** 2026-12-17

## 1. Objective

Prepare MusicHub to use Auth-Gateway's future **Other Providers** capability for non-identity provider credentials and optional user-delegated authorization. MusicHub must remain independently buildable and operational while that Auth-Gateway capability is not yet available.

The agreed Auth-Gateway top-level categories are **Identity Providers** and **Other Providers**. Music providers are instances of Other Providers, not a separate top-level category.

## 2. Responsibility split

| Concern | Auth-Gateway (future capability) | MusicHub |
|---|---|---|
| Consumer application identity/login | Issues and validates its own OIDC identity/token contract | Authenticates its API caller using the published Auth-Gateway consumer contract |
| External provider registration and shared lifecycle | Owns reusable provider definitions/instances and global enablement | Consumes the effective provider metadata/capabilities |
| Application-level provider credentials | Secure custody, scope, rotation, revocation and audit | Requests authorized access for its registered consumer identity; does not keep a second credential vault |
| User-delegated provider connections | Consent, provider-specific authorization, token custody/refresh/revocation and user connection lifecycle | Requests user-scoped access only for a feature that genuinely requires it |
| Music API execution | Does not own MusicHub's search/normalization behavior | Executes provider API calls, handles pagination/rate limits, normalizes responses and exposes Discovery |
| Catalog associations | No ownership | Consumer such as RockPedia confirms and persists catalog-to-recording associations |

## 3. Two independent authorization modes

### 3.1 Application-level credentials

Credentials used by MusicHub to call a provider API on behalf of a registered consumer application. Examples include an API key or OAuth client-credentials grant.

The eventual contract must define:
- how MusicHub is registered and authorized as a consumer;
- how a provider instance is granted to that consumer and which capabilities/scopes are allowed;
- whether Auth-Gateway brokers outbound calls or issues short-lived, audience-bound access material;
- how rotation, revocation, expiry, provider disablement and audit are surfaced;
- how MusicHub obtains access without receiving or persisting long-lived provider secrets.

The final design must not be assumed to return raw secrets to MusicHub. A brokered call or short-lived credential/token model should be evaluated first.

### 3.2 User-delegated provider connections

An optional connection made by an individual user to their own account at a provider. This is distinct from:
- the user's login to the consumer application through Auth-Gateway;
- application-level provider credentials used by MusicHub for public catalog access.

The future contract must cover consent, scopes, callback ownership, secure token custody, refresh/rotation, revocation, user-to-consumer isolation and audit. Public catalog search and public track URLs must continue to work without a personal provider connection whenever the upstream API permits it.

## 4. MusicHub architecture seam

The accepted Clean Architecture dependency direction already provides the correct place for this integration:

- **Application** will define a narrow port for resolving an authorized provider access context for a consumer and, when needed, a user context. The port will express MusicHub's needs, not Auth-Gateway's internal types or database model.
- **Infrastructure** will implement that port using the eventual, versioned Auth-Gateway contract.
- **API/Host** will authenticate the calling consumer and establish trusted consumer/user context; callers must not choose arbitrary consumer IDs or escalate their own provider grants.
- **Domain** will remain unaware of Auth-Gateway, OAuth, access tokens and provider credential storage.
- **Contracts** will expose only MusicHub's own public API DTOs, never Auth-Gateway secret or persistence models.
- **Provider adapters** will receive only the minimum authorized access material needed for a specific outbound operation.

Do not introduce an Auth-Gateway SDK dependency, HTTP client, guessed endpoint, credential DTO or concrete port implementation until the cross-project contract is reviewed and stable. This is intentional: it avoids coupling MusicHub to the current OIDC-only implementation or inventing a secret-distribution mechanism.

## 5. Compatibility and security invariants

- Auth-Gateway's current OIDC identity-provider registry, per-client identity-provider allowlist, ExternalIdentity records, OIDC grants and BFF sessions are not generic Other Provider infrastructure.
- MusicHub provider enablement/capabilities and Auth-Gateway consumer grants are separate controls; a provider is usable only when both policies permit it.
- Application credentials and user-delegated connections must be separate, least-privilege, independently revocable and audited.
- Never put provider secrets, access tokens or refresh tokens in MusicHub public contracts, consumer configuration, logs, diagnostics or continuation tokens.
- Do not infer user delegation from an application login or an OIDC identity token.
- Preserve deterministic Discovery behavior and partial-provider-failure handling when Auth-Gateway is unavailable; define explicit fail-closed behavior for operations that require credentials.
- Auth-Gateway and MusicHub keep independent repositories, databases, release lifecycles and development workflows.

## 6. Delivery gates

1. Auth-Gateway records and prioritizes the generic Other Providers requirement through its own workflow.
2. Auth-Gateway designs and reviews provider/consumer grants, credential custody and delegated-authorization contracts.
3. Both projects review a versioned integration contract and threat model.
4. MusicHub adds the Application port and Infrastructure adapter against that agreed contract, with contract tests and a local fake implementation.
5. End-to-end integration is enabled only after Auth-Gateway implementation and its own validation are complete.

Until those gates are met, this document is architectural preparation only. MusicHub's initial core must not require the future capability.
