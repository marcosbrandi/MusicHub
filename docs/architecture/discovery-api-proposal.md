# Discovery API — Initial Contract Proposal

**Status:** Proposal for review; not an accepted architecture decision  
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
- `query` is optional when sufficient structured context is supplied; validation must require at least one useful search input.
- `providers` is optional. If omitted, search all providers enabled for the application and supporting that search capability. If supplied, it is an intersection with the application's enabled-provider allowlist; it can never expand permissions.
- Context fields are optional and are hints, not assertions. Unsupported fields are ignored by a provider adapter and must not cause invented values.
- The same common request can be specialized by entity route. Irrelevant context fields may be ignored or rejected consistently; the exact validation policy remains open.
- `pageSize` is a requested maximum, subject to server/provider limits.
- `continuationTokens` is opaque to consumers and holds independent continuation state per provider. Consumers must treat it as an uninterpreted value and pass it back unchanged.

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
- MusicHub wraps each provider's pagination state in an opaque continuation token.
- Tokens are scoped to the consumer application, operation, query/context and provider set; callers must not be able to alter their contents.
- Each provider advances independently. A consumer can continue successful provider streams even if another provider failed.
- A provider that returns no continuation state is considered complete.
- The server enforces a maximum page size, token lifetime and token size.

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

Exact HTTP status mapping, retry behavior, caching and audit-event taxonomy remain open.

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

Each provider group should expose an optional safe error object with a stable MusicHub error code, a non-sensitive message and optional `retryAfterSeconds`. It must not expose exception text, provider response bodies, internal URLs or secrets. The final public enum and error-code taxonomy require approval.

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

This keeps provider-specific outages from being confused with API-wide failures. Exact problem-details schema, error codes and the behavior when no providers are enabled remain open.

## 8.5 Authentication boundary

Discovery and provider capability listing require authenticated consumer-application identity. The API must derive consumer identity and effective grants from trusted server-side authentication context. It must not accept an application ID, provider grant or user identity as an authoritative request field.

Ordinary public-catalog search must not require a user's personal provider connection. User-delegated authorization is a separate, later capability and must not be inferred from the consumer application's login.

The current Auth-Gateway OIDC implementation does not yet define the generic Other Providers contract. Therefore, this proposal defines the security requirement but does not select an Auth-Gateway endpoint, claim shape, token exchange or credential-brokering mechanism. Production authentication wiring remains gated on the reviewed Auth-Gateway consumer contract. Automated tests may use explicit test authentication only.

## 9. Decisions still required

- Route naming is approved: `/api/v1/discovery/releases/search` represents provider release/catalog objects, including albums, EPs and singles.
- Approve the recommended provider-grouped response or request a flattened alternative.
- Approve distinct Artist/Release/Track result DTOs and their normalized fields.
- Decide exact capability taxonomy and status/error enums.
- Set page-size limits and continuation-token lifetime.
- Decide whether provider detail endpoints are needed in the first consumer workflow.
- Verify authentication claims and application identity against the current Auth-Gateway contract.
- Validate provider API availability, terms, rate limits and permitted use before selecting integrations.

Until these are reviewed, this document is a proposal and must not be treated as an approved public API contract.


## 10. Approved naming decision — 2026-12-17

The project owner approved `Release` as the public MusicHub concept for provider catalog objects representing albums, EPs, singles and similar releases. The collection and route use the plural `releases`; the search route is `POST /api/v1/discovery/releases/search`. This is MusicHub terminology and does not rename or redefine RockPedia's `Title` domain entity. Other contract details in this proposal remain recommendations/open decisions until separately approved.
