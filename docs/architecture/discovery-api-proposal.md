# Discovery API — Initial Contract Proposal

**Status:** Owner-approved initial contract baseline; implementation and integration remain subject to technical validation  
**Date:** 2026-12-17  
**Scope:** First functional vertical slice of MusicHub

This document proposes an initial HTTP contract for deterministic provider discovery. It deliberately does not select providers, finalize the provider configuration schema, or define Auth-Gateway integration.

## 1. Goals and non-goals

The first slice should let an authenticated consumer application search enabled music providers through one stable MusicHub contract.

It should:
- accept free-text queries and optional structured context;
- allow a consumer to restrict a search to a subset of its enabled providers;
- normalize results while preserving provider identity and provider-specific IDs/URLs;
- report provider-level success, failure and pagination independently;
- tolerate providers that do not support every search type or context field;
- keep provider-specific raw response schemas out of the public contract.

It should not:
- create or confirm associations with a consumer's catalog records;
- import or modify consumer catalog records such as artists, releases or tracks;
- play, proxy or host audio;
- require user-delegated OAuth merely to search a public catalog;
- make AI or AI-Gateway a dependency.

A search result is a candidate only. The consumer remains responsible for editorial review and persistence of any association.

## 2. Proposed endpoint shape

Use a versioned REST boundary and POST for search operations because structured context can become larger than a practical query string.

| Method | Route | Purpose |
|---|---|---|
| POST | `/api/v1/discovery/artists/search` | Search artists |
| POST | `/api/v1/discovery/releases/search` | Search albums, EPs, singles and other provider release entities |
| POST | `/api/v1/discovery/tracks/search` | Search individual provider tracks/recordings |
| GET | `/api/v1/providers` | Return providers and capabilities effective for the authenticated consumer application |

The three search routes are proposed as the initial MVP. Provider detail retrieval (artist/release/track by provider key and external ID) should be a later slice unless a concrete first consumer workflow demonstrates it is required immediately.

The route and public entity name are `releases`, covering albums, EPs, singles and other provider release/catalog objects.

## 3. Search request

A common request shape is proposed for all three search operations:

```json
{
  "query": "Comfortably Numb",
  "providers": ["spotify", "deezer"],
  "context": {
    "artistName": "Pink Floyd",
    "releaseName": "The Wall",
    "releaseYear": 1979,
    "trackNumber": 6,
    "durationMs": 382000,
    "isrc": null,
    "barcode": null,
    "catalogNumber": null,
    "countryCode": "GB",
    "format": "LP"
  },
  "pageSize": 20,
  "continuationTokens": {}
}
```

Contract rules:
- Each route should have an entity-specific request DTO, sharing only a small common envelope (query, providers, pageSize, continuationTokens). Entity-specific context belongs in a typed context object; avoid one oversized context DTO full of irrelevant nullable fields.
- query may be omitted only when route-specific context contains useful search criteria. Reject an empty query with no meaningful context.
- providers is optional. If omitted, search all providers enabled for the application and supporting that capability. If supplied, it is intersected with the application's enabled-provider allowlist and can never expand permissions.
- Context fields are optional hints, not assertions. Unsupported fields are ignored; malformed supplied values are rejected at the API boundary.
- pageSize defaults to 20 and is capped at 50 by MusicHub.
- continuationTokens is an opaque map keyed by provider key. Consumers pass each token back unchanged; pagination advances independently per provider.

Release is the public MusicHub catalog concept; it is intentionally independent of RockPedia's domain terminology. The exact field set should be kept focused on useful cross-provider search hints. Provider-specific parameters should not leak into the common request DTO.

## 4. Search response

Proposed response shape:

```json
{
  "results": [
    {
      "provider": {
        "key": "spotify",
        "displayName": "Spotify"
      },
      "items": [
        {
          "externalId": "provider-item-id",
          "entityType": "track",
          "name": "Comfortably Numb",
          "url": "https://provider.example/track/provider-item-id",
          "artistName": "Pink Floyd",
          "releaseName": "The Wall",
          "trackNumber": 6,
          "durationMs": 382000,
          "releaseDate": "1979-11-30",
          "isrc": null,
          "artwork": {
            "url": "https://images.example/artwork",
            "width": 640,
            "height": 640
          }
        }
      ],
      "continuationToken": null,
      "hasMore": false,
      "status": "succeeded",
      "warning": null
    }
  ],
  "correlationId": "..."
}
```

Important semantics:
- **Recommended default: keep results grouped by provider.** This preserves provenance, independent paging and provider-level status. It also avoids implying that MusicHub has established cross-provider identity or deduplicated recordings.
- Each provider result includes its own continuation token and status. A timeout or quota response from one provider must not erase successful results from another.
- Provider-level statuses should distinguish at least succeeded, unavailable/temporarily failed, rate-limited and unsupported capability. The final enum and error schema remain open.
- Missing metadata stays null/absent. MusicHub must not fabricate ISRC, release dates, track numbers, artwork or durations.
- `externalId` and `url` identify the provider's specific item/recording. They do not prove equivalence to a composition or consumer catalog entity.
- Raw provider payloads are not returned in public responses by default. Diagnostics may retain a sanitized, access-controlled trace separately.

The normalized item should use entity-specific contracts: `ArtistSearchResult`, `ReleaseSearchResult` and `TrackSearchResult` (names illustrative). Because each route already identifies the searched entity type, repeating `entityType` on every item is unnecessary. Shared provider identity and common metadata can be factored into small reusable value contracts, without forcing unrelated fields into one oversized DTO.

## 5. Provider capability discovery

`GET /api/v1/providers` should return only providers that are globally enabled and enabled for the authenticated consumer application, together with capabilities usable by that application.

A provider's capability list should distinguish search support by entity type (artists, releases, tracks) and may later include detail lookup, artwork, identifiers and user-authorized features. The taxonomy is not finalized by this proposal.

The consumer's configured provider list remains the allowlist. A caller cannot invoke a provider merely by naming it in a request.

## 5.1 Response-shape alternatives and recommendation

Two shapes were considered:

1. **Provider-grouped response (recommended):** one entry per provider, each with its own items, status and continuation token. This makes partial failure and independent paging explicit and preserves the source of every candidate.
2. **One flattened result list:** simpler for a consumer UI to bind, but requires a separate provider-outcome collection and still cannot provide one meaningful global ordering or page cursor across providers with different ranking and pagination rules. It also makes it easier for consumers to overlook provider-level failures or provenance.

The API should return the provider-grouped form. A consumer that wants a unified list can flatten the groups locally while retaining provider metadata on every item. MusicHub should not globally sort, deduplicate or merge results across providers in the initial contract.

This is a recommendation in the proposal, not an accepted decision. The user/project owner must approve the public contract before implementation.

## 6. Pagination and partial failure

Providers expose different pagination models. The public API should not force consumers to understand provider-specific page numbers, offsets or cursors.

Proposal:
- MusicHub wraps each provider's pagination state in an opaque, integrity-protected continuation token.
- Tokens are scoped to the authenticated consumer, operation, normalized query/context, effective provider set and expiry; they cannot be reused with a different search or consumer.
- Each provider advances independently. A consumer can continue successful provider streams even if another provider failed.
- A continuation request queries only providers represented by supplied continuation tokens. Providers without a token are not restarted; they are complete or not safely resumable for that continuation cycle.
- A provider that returns no continuation state is complete; failed providers receive no token unless safely resumable.
- Recommended defaults: page size 20, hard maximum 50, token lifetime 15 minutes. These are MusicHub limits, not promises about upstream limits.
- Reject oversized, expired, malformed or mismatched tokens with HTTP 400 and a stable safe error code.

Whether tokens are stateless signed payloads or server-side persisted handles is an implementation decision, not part of the public contract.

## 7. Security and operational behavior

- All discovery endpoints require authenticated consumer-application identity.
- Provider allowlists are enforced server-side, not trusted from the request.
- User-delegated authorization is not required for ordinary public catalog search.
- Secrets never appear in consumer configuration, API responses, logs or continuation tokens.
- Apply per-application quotas, provider-specific rate limits, request timeouts, response-size limits and cancellation.
- One provider failure should normally be represented as a provider-level outcome, not a total request failure. Invalid consumer authentication, invalid request shape and authorization violations remain request-level HTTP errors.
- Do not expose internal endpoint URLs, credentials, stack traces or raw provider responses.
- Correlation IDs should connect consumer request, provider calls and sanitized operational logs.

Recommended HTTP/provider boundary and no-provider behavior:
- HTTP 400 for malformed input or invalid/expired/mismatched continuation tokens.
- HTTP 401 for missing/invalid consumer authentication.
- HTTP 403 with a generic provider_not_available error when an explicitly requested provider is unknown, disabled or outside the consumer grant; do not reveal which condition applies.
- HTTP 429 only for MusicHub's own consumer-level quota enforcement.
- HTTP 200 for valid requests whose provider outcomes can be represented, including partial failure. If no providers are enabled or support the operation, return results: [] with the correlation ID; do not fabricate provider failures.
- HTTP 5xx only when MusicHub cannot produce a meaningful response due to its own failure.

Exact Problem Details extensions, the complete stable error-code catalogue, retry policy, caching and audit-event taxonomy remain implementation details to validate.

## 8. Initial vertical-slice implementation sequence

1. Define Contracts request/response DTOs and validation rules.
2. Define Application use cases and provider-search ports.
3. Implement a deterministic orchestration path with test provider implementations; do not depend on live provider credentials.
4. Add API endpoints, consumer authentication/authorization boundary and OpenAPI descriptions.
5. Add Client typed methods and contract tests.
6. Add tests for provider filtering, partial failure, empty results, pagination token round-trip, unsupported capabilities and malformed requests.
7. Only after the contract is reviewed, validate candidate providers' official APIs and terms and implement the first real adapter(s).

No UI or reusable Blazor component should be coupled to unreviewed discovery DTOs.

## 8.1 Candidate normalized fields for review

The following fields are a concrete starting point for contract review, not an approved schema. Fields absent from a provider response remain null or are omitted; adapters must not infer facts that the provider did not supply.

### Artist result

| Field | Suggested type | Meaning |
|---|---|---|
| `externalId` | string | Stable identifier assigned by this provider |
| `name` | string | Provider's display name |
| `sortName` | string? | Provider-supplied sorting form, when available |
| `artistType` | string? | Provider's artist/group classification, without forcing a universal enum prematurely |
| `countryCode` | string? | ISO 3166-1 alpha-2 when supplied |
| `disambiguation` | string? | Provider-supplied distinguishing text |
| `genres` | string[] | Provider-supplied genre labels |
| `url` | URI? | Public provider page for this artist |
| `images` | ArtworkImage[] | Provider artwork URLs and dimensions |

### Release result

| Field | Suggested type | Meaning |
|---|---|---|
| `externalId` | string | Provider-specific release/catalog identifier |
| `name` | string | Provider's display title |
| `releaseType` | string? | Provider classification such as album, single, EP, compilation or other |
| `releaseDate` | date? | Provider-supplied release date |
| `totalTracks` | integer? | Track count when supplied |
| `countryCode` | string? | Country/market of this provider release object, when supplied |
| `label` | string? | Label name |
| `catalogNumber` | string? | Catalog number |
| `barcode` | string? | UPC/EAN or provider-supplied barcode |
| `artists` | ProviderArtistCredit[] | Artists credited by the provider |
| `url` | URI? | Public provider page |
| `images` | ArtworkImage[] | Artwork URLs and dimensions |

The approved public entity and route name is `Release` / `releases`, covering albums, EPs, singles and other provider release/catalog objects. The public contract describes the provider's catalog object and does not import RockPedia's `Title` domain model.

### Track result

| Field | Suggested type | Meaning |
|---|---|---|
| `externalId` | string | Provider-specific track/recording identifier |
| `name` | string | Provider's display name |
| `durationMs` | integer? | Duration in milliseconds |
| `trackNumber` | integer? | Track number when supplied |
| `discNumber` | integer? | Disc/volume number when supplied |
| `isrc` | string? | ISRC when supplied by provider |
| `explicit` | boolean? | Provider's explicit-content flag |
| `artists` | ProviderArtistCredit[] | Artists credited on this provider track |
| `release` | ProviderReleaseReference? | Minimal provider release context, if supplied |
| `url` | URI? | Public provider page for this specific track/recording |
| `images` | ArtworkImage[] | Artwork supplied for the track/release |

Shared value shapes under consideration:

- `ProviderArtistCredit`: provider artist external ID, display name and optional provider artist URL.
- `ProviderReleaseReference`: provider release external ID, display name, optional release date and URL.
- `ArtworkImage`: absolute HTTPS URL and optional width/height.

Do not include playable audio, proxy URLs, provider credentials or raw provider payloads in these normalized search DTOs. A public provider URL is a navigation link, not a playback guarantee.

## 8.2 Provider outcome semantics

Recommended provider outcome values:

| Status | Meaning | Retry guidance |
|---|---|---|
| `succeeded` | Provider search completed; items may be empty | No retry required |
| `unsupported` | Provider does not implement this search capability | Do not retry |
| `rateLimited` | Provider rejected/throttled the request due to its quota | Retry only after the supplied delay, if any |
| `temporarilyUnavailable` | Timeout, transient network/service failure or temporary provider outage | Bounded retry policy may apply |
| `failed` | Non-transient provider-specific failure that can be safely represented | Do not automatically retry unless classified |

Each provider group should expose an optional safe error object with a stable MusicHub error code, a non-sensitive message and optional `retryAfterSeconds`. It must not expose exception text, provider response bodies, internal URLs or secrets. The public provider outcome enum is accepted as listed above. The internal classification rules and final stable error-code catalogue remain implementation details to validate.

A successful empty result is distinct from an unsupported capability and from a provider failure.

## 8.3 Request validation and pagination recommendations

- Default `pageSize`: 20; proposed hard maximum: 50. These values are recommendations for review and can be adjusted after provider-limit validation.
- Consumer identity is derived from the authenticated server-side principal, never from a caller-supplied application ID.
- If a caller explicitly names a provider that is unknown or not enabled for that consumer, reject the request rather than silently broadening or changing the provider set. The exact non-enumerating HTTP error response needs review.
- The continuation token must bind the authenticated consumer, operation, normalized query/context, effective provider set and expiry. A token replayed with a different query or consumer must be rejected.
- Provider pagination advances independently. A provider without another page returns no token and `hasMore = false`.
- Do not promise global ranking, cross-provider deduplication or cross-provider identity resolution.

## 8.4 HTTP-level versus provider-level outcomes

The recommended boundary is:

- HTTP 400 for malformed or semantically invalid search input.
- HTTP 401 for missing/invalid consumer authentication.
- HTTP 403 for a consumer attempting to use a provider outside its effective grant.
- HTTP 429 for MusicHub's own consumer-level quota enforcement, with standard retry guidance where available.
- HTTP 200 when the discovery operation itself was valid and provider outcomes can be represented in the provider-grouped response, including partial failure or all-provider temporary failure.
- HTTP 5xx only for a MusicHub-wide failure that prevents a meaningful discovery response.

This keeps provider-specific outages from being confused with API-wide failures. Exact Problem Details extensions, the complete stable error-code catalogue and MusicHub-wide quota policy remain implementation details to validate. The no-eligible-provider behavior is approved: HTTP 200 with an empty results collection and correlation ID.

## 8.5 Authentication boundary

Discovery and provider capability listing require authenticated consumer-application identity. The API must derive consumer identity and effective grants from trusted server-side authentication context. It must not accept an application ID, provider grant or user identity as an authoritative request field.

Ordinary public-catalog search must not require a user's personal provider connection. User-delegated authorization is a separate, later capability and must not be inferred from the consumer application's login.

The current Auth-Gateway OIDC implementation does not yet define the generic Other Providers contract. Therefore, this proposal defines the security requirement but does not select an Auth-Gateway endpoint, claim shape, token exchange or credential-brokering mechanism. Production authentication wiring remains gated on the reviewed Auth-Gateway consumer contract. Automated tests may use explicit test authentication only.

## 9. Remaining validation gates

The owner-approved initial contract is recorded in section 11 and is not awaiting another approval. The following implementation and integration gates remain:

- Verify consumer identity claims and application authentication against the future Auth-Gateway consumer contract. The current API remains closed by default.
- Define the provider registry, consumer grants and capability availability model in their separately reviewed slices.
- Validate official provider API availability, terms, rate limits and permitted use before selecting live integrations.
- Add Client typed methods and contract tests when a real consumer workflow is introduced.
- Add Artist and Track search vertical slices after the Release slice is technically accepted.
- Keep provider detail lookup deferred unless a concrete consumer workflow demonstrates the need.

These gates do not reopen the approved response shape, status model, pagination defaults or HTTP boundary described in section 11.


## 10. Approved naming decision — 2026-12-17

The project owner approved `Release` as the public MusicHub concept for provider catalog objects representing albums, EPs, singles and similar releases. The collection and route use the plural `releases`; the search route is `POST /api/v1/discovery/releases/search`. This is MusicHub terminology and does not rename or redefine RockPedia's `Title` domain entity. Other contract details in this proposal remain recommendations/open decisions until separately approved.


## 11. Consolidated recommendations for owner approval — 2026-12-17

The project owner approved the following consolidated baseline on 2026-12-17. It is the accepted initial Discovery API contract and supersedes earlier proposal text that described these items as awaiting approval:

1. Provider-grouped response, with independent status, items and continuation token per provider. No cross-provider sorting, deduplication or identity resolution.
2. Separate request/result contracts for Artist, Release and Track. Share only a small request envelope and small value objects; keep entity-specific context typed. Do not repeat entityType on route-specific results.
3. Provider outcome values: succeeded, unsupported, rateLimited, temporarilyUnavailable and failed. Successful empty results are succeeded with an empty item list.
4. Safe provider error metadata: stable MusicHub code, sanitized message and optional retry delay. Never expose raw payloads, exception details, internal URLs or secrets.
5. Pagination: default page size 20, hard maximum 50, opaque integrity-protected per-provider continuation tokens bound to consumer, operation, normalized query/context and provider set; 15-minute expiry.
6. An explicitly requested unknown, disabled or ungranted provider receives the same generic HTTP 403 response (provider_not_available) to avoid provider enumeration.
7. A valid request with no eligible providers returns HTTP 200 and an empty results collection plus correlation ID. No synthetic provider failures are created.
8. HTTP 400 for invalid requests/tokens, 401 for missing/invalid consumer authentication, 429 for MusicHub consumer quota, and 5xx only for MusicHub-wide failures. Provider outages remain provider-level outcomes under HTTP 200.
9. Provider detail lookup is deferred from the first MVP; add it only when a concrete consumer workflow requires it.

The approved contract does not resolve the future Auth-Gateway consumer authentication contract or select/authorize any real provider. Both remain separate validation gates.


## 12. Owner approval and implementation status — 2026-12-17

The project owner approved the consolidated recommendations in section 11. They are now the accepted baseline for the initial Discovery API contract. This supersedes the earlier statements in sections 9 and 11 that the recommendations were awaiting approval.

The first implementation slice is the Release search route. The current branch implements typed discovery DTOs for Artist, Release and Track; the Release search application port/orchestrator; provider-grouped outcomes; request validation; opaque Data Protection continuation tokens scoped to consumer, operation, normalized search and provider; the protected API route; and application-level tests.

Implementation constraints:
- The API uses a closed-by-default authentication scheme until a reviewed Auth-Gateway consumer identity contract is available. No credentials or claims are fabricated, and unauthenticated requests are rejected.
- The default provider access implementation denies all providers. This intentionally produces a valid HTTP 200 response with an empty results collection until a separately reviewed provider grant/configuration source is connected.
- No live provider adapter, provider credential, Auth-Gateway code or AI-Gateway dependency is introduced.
- Artist and Track contracts are defined, but their endpoints and use cases are later vertical slices.
- The API returns sanitized provider-level outcomes for timeout/network/unknown provider exceptions and does not expose exception text.

Remaining independent gates: Auth-Gateway consumer authentication contract; provider definition/grant/configuration model; validation of official provider APIs, terms, quotas and permitted use. These do not block deterministic application-level contract tests.
