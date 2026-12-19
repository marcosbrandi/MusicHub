# MusicHub --- Foundation Document

**Status:** Initial foundation --- decisions consolidated from project
discussions; repository is public and MIT-licensed\
**Date:** 2026-12-16\
**Purpose:** Working source of truth for the MusicHub project. Confirmed
decisions are separated from proposals and open questions.

------------------------------------------------------------------------

## 1. Project overview

MusicHub is an independent, reusable music-provider integration and
discovery service. Its initial consumer is RockPedia, but it must be
designed so other applications can consume it without depending on
RockPedia's domain model.

MusicHub provides a consistent API over external music providers. It
searches provider catalogs, retrieves provider metadata, normalizes
results, and exposes provider-specific identifiers and URLs.

MusicHub is **not** a streaming service and does not play or host music.
Playback and listening remain with the external providers.

### 1.1 Core objectives

-   Integrate multiple external music providers behind a consistent API.
-   Allow administrators to configure and enable providers centrally.
-   Support adding conventional providers through configuration rather
    than requiring a MusicHub code change for every integration.
-   Expose discovery/search operations to consumer applications.
-   Normalize provider responses into common contracts.
-   Support per-application provider availability.
-   Support optional user-delegated provider connections for features
    that require personal authorization.
-   Supply reusable .NET client and Blazor components for consumer
    applications.
-   Keep MusicHub independent of any single consumer's catalog model.

### 1.2 Initial consumer

RockPedia is the first planned consumer. It owns its music encyclopedia
and catalog, including Artists, Titles, Releases, Songs and track
entries. MusicHub must not duplicate or become the system of record for
that catalog.

------------------------------------------------------------------------

## 2. Technology and architectural baseline

The intended baseline follows the conventions used by the RockPedia
project:

-   .NET 11
-   C#
-   Clean Architecture
-   Vertical Slices
-   Blazor for the web UI
-   MudBlazor for UI components
-   PostgreSQL
-   Docker for development
-   .NET Aspire for local orchestration
-   OpenAPI for the HTTP API
-   No JavaScript unless a genuine platform limitation leaves no
    practical Blazor/.NET alternative.

The solution should favor clear boundaries, reusable contracts, small
focused files and feature-oriented organization. Avoid putting
substantial application logic in `Program.cs` or coupling
domain/application logic to Blazor.

The precise solution/project layout should be aligned with the current
RockPedia repository conventions before scaffolding.

------------------------------------------------------------------------

## 2.1 GitHub repository and branch convention

The GitHub repository must use **`master` as its default and canonical
branch**. Repository creation, initial setup, CI workflows, documentation
and branch policies must treat `master` as the primary integration
branch. Other branches may be created for feature work, fixes and
experiments, but `master` remains the default branch.

------------------------------------------------------------------------

## 3. System boundaries and responsibilities

### 3.1 MusicHub

MusicHub is responsible for:

-   Provider registry and configuration.
-   Provider enablement and capabilities.
-   Provider authentication needed by MusicHub to access provider APIs.
-   Dynamic provider integration where feasible.
-   Provider search and detail retrieval.
-   Normalization of provider responses.
-   Returning external IDs, URLs and provider metadata.
-   Application-level provider configuration.
-   Provider discovery API and reusable consumer integration libraries.
-   Provider-specific diagnostics, resilience and operational controls.

MusicHub's initial core must be deterministic and must not depend on AI.

### 3.2 RockPedia

RockPedia remains responsible for its own catalog and editorial
workflow:

-   Authoritative Artist, Title, Release, Song and track-entry records.
-   Direct-search user interface for administrators.
-   Review and selection of MusicHub search results.
-   Duplicate detection and catalog validation.
-   Importing selected metadata into RockPedia.
-   Confirmation and persistence of associations between RockPedia
    catalog entries and external provider tracks.
-   Regular-user presentation of provider links.

Confirmed provider associations should initially be owned and persisted
by RockPedia, not by MusicHub. MusicHub may maintain provider-side
search/cache data, but it must not silently become the owner of
RockPedia's catalog relationships.

### 3.3 Auth-Gateway

Auth-Gateway is the shared platform for consumer application identity and
authentication, and is intended to evolve into a flexible, extensible
platform for managing external providers of different categories. Its
scope is not restricted to identity providers: it may centrally manage
Identity Providers and Other Providers. Other Providers covers every
non-identity external service, including music, payments, storage,
messaging and arbitrary APIs; it is not a music-specific category.

The architecture must use a common provider-management foundation
(registration, configuration, enablement, secure credential references,
auditing, lifecycle and diagnostics) while keeping category-specific
capabilities, protocols, credentials and authorization flows isolated
behind specialized adapters.

The existing upstream OpenID Connect (OIDC) identity-provider registry
remains the first supported provider category. Its OIDC discovery,
authorization-code sign-in, ExternalIdentity records and per-client
identity-provider allowlist remain valid for identity federation. They
must not be mistaken for MusicHub catalog-provider configuration or
authorization to non-identity external services.

For MusicHub, the planned Auth-Gateway Other Providers capabilities include
two distinct authorization modes:

1. **Application-level provider credentials:** credentials used by
   MusicHub to access a provider API on behalf of a consumer application,
   such as API keys or OAuth client-credentials grants. These credentials
   require secure storage, scoped retrieval, rotation and audit controls.
2. **User-delegated provider connections:** authorization by an individual
   user to access their own provider account, where a provider requires
   it. This requires provider-specific OAuth 2.0 authorization, scopes,
   callback handling, token custody, refresh/rotation and revocation.

These capabilities must be separate from the consumer application's
own Auth-Gateway login session and from upstream OIDC identity
federation. A music provider may support public track URLs or catalog
search without requiring a personal user connection; personal
authorization is optional and capability-dependent. Music services are
classified under Other Providers, not as a separate top-level category.

MusicHub must consume the appropriate Auth-Gateway contracts rather
than reusing the OIDC identity-provider allowlist as its music-provider
registry. The exact generic provider model, category/adapter contracts,
credential APIs and consumer authorization model remain to be designed
jointly in Auth-Gateway and MusicHub before implementation. The prepared
MusicHub-side boundary and delivery gates are recorded in
[Auth-Gateway Integration Boundary](auth-gateway-integration.md).

### 3.4 AI-Gateway

AI-Gateway is not a dependency of MusicHub's initial core. RockPedia's
existing AI agents remain RockPedia-specific and use AI-Gateway.

MusicHub may gain its own optional AI-agent capabilities in a future
phase. Such capabilities would be MusicHub features, separately scoped,
and must not be required for MusicHub's basic discovery API.

------------------------------------------------------------------------

## 4. Provider integration architecture

### 4.1 Dynamic provider configuration

A primary design goal is to add and configure conventional providers
without changing or recompiling MusicHub.

The proposed configuration-driven integration engine should support,
where applicable:

-   Stable provider key and display name.
-   Website and logo/icon metadata.
-   Enabled/disabled state.
-   Declared capabilities.
-   API base URL and endpoint definitions.
-   HTTP methods and request mappings.
-   Query, path and body parameter mappings.
-   Authentication configuration or secure secret references.
-   JSON response mappings into MusicHub's normalized contracts.
-   Pagination.
-   Timeouts, retries, rate limits and quotas.
-   Connection/test operations and diagnostics.

Provider secrets must not be stored as plaintext in consumer
configuration or exposed through public APIs. Credential storage and
authorization should follow the Auth-Gateway integration model.

Dynamic endpoint execution requires security controls, including HTTPS
requirements where appropriate, endpoint allowlists, SSRF protection,
response-size limits, timeouts, secret isolation and audit logging.

### 4.2 Limits of configuration-driven integrations

The no-code/configuration approach is the preferred default for
conventional REST/JSON APIs. Providers with unusual authentication,
cryptographic request signing, proprietary protocols or other bespoke
behavior may require a custom adapter/extension.

The architecture should make custom code the exception rather than
hardcoding every provider as a permanent first-class module.

Provider availability, API terms, permissions and technical feasibility
must be validated before implementing individual integrations. Do not
assume every music service offers a supported public API or the same
capabilities.

### 4.3 Provider metadata and capabilities

MusicHub should maintain a provider registry with stable machine keys
independent of display names and icons. It should expose provider
metadata and capabilities to authorized consumer applications.

The exact capability taxonomy remains to be designed.

------------------------------------------------------------------------

## 5. Discovery API

MusicHub must expose discovery functionality through its REST API.
Discovery is a first-class service capability, not an internal-only
implementation detail.

Initial operation categories are expected to include:

-   Search artists.
-   Search albums/titles.
-   Search tracks.
-   Retrieve artist details.
-   Retrieve album/title details, including track listings where
    available.
-   Retrieve track details.

Exact route names, request contracts, pagination and versioning remain
to be finalized.

### 5.1 Normalized results

MusicHub should normalize provider-specific responses into common
contracts. Consumer applications should not need to understand each
provider's raw response schema.

Search results may include, depending on provider capability:

-   Provider key and display metadata.
-   External entity/track ID.
-   Provider URL.
-   Name/title and artist information.
-   Album/title information.
-   Track number and duration.
-   Release date/year.
-   Artwork references.
-   ISRC and other identifiers where available.
-   Additional provider metadata where useful.

Missing or unsupported values must remain optional rather than being
fabricated.

### 5.2 Search context

The API should support both free-text queries and structured/contextual
search. For RockPedia, useful context may include Artist, Title,
Release, Song/track entry, track number, duration, label, catalog
number, barcode, ISRC, release year, country and format.

A consumer may provide the context it has; MusicHub should not require
every field.

### 5.3 Provider-specific recordings

External provider IDs and URLs identify specific provider
items/recordings, not necessarily an abstract musical composition.
Matching must account for studio, live, remastered, cover, translated
and alternate versions.

The consumer's catalog model should determine the appropriate
association granularity. For RockPedia, matching at the Title
track-entry level may be more accurate than assuming a Song always has
one definitive recording.

------------------------------------------------------------------------

## 6. Consumer application configuration

Provider availability is configured at the **application level**.

Each consumer declares which MusicHub providers it is allowed to use.
MusicHub owns the global provider registry and validates that requested
providers exist and are globally enabled.

The configuration should follow the provider-list convention used by
Auth-Gateway consumers, rather than a collection of provider-specific
boolean flags.

Illustrative shape (exact property names to be aligned with
Auth-Gateway):

``` json
{
  "MusicHub": {
    "Enabled": true,
    "Providers": [
      "Spotify",
      "Deezer",
      "AppleMusic"
    ]
  }
}
```

The consumer configuration must not contain provider API credentials or
secrets.

MusicHub should expose the effective provider list/capabilities
available to the authenticated consumer.

------------------------------------------------------------------------

## 7. User-level provider connections and display preference

Application configuration and personal user connections are separate
concerns.

A user may have connected one music-provider account but not another.
User-delegated connections are optional. Their management through
Auth-Gateway is a future integration requirement, not a capability that
can be assumed from its current OIDC identity-provider implementation.

Users should be able to choose between two display preferences:

1.  **Show all available providers:** show all applicable provider
    links, even if the user has not connected a personal account.
2.  **Show only connected providers:** show applicable provider links
    only for providers whose accounts the user has connected.

A public provider URL should remain available without a personal OAuth
connection when the provider supports public access. Connecting an
account is required only for features that actually need personal
authorization.

Potential future examples include listening history, personalized
recommendations, account-specific data and playback control, subject to
provider API capabilities and permissions.

------------------------------------------------------------------------

## 8. Provider links and button visibility

Provider availability varies by song/track entry. One song may have a
Spotify link only, another may have Spotify and Deezer links, and
another may have a link from a different provider.

The effective visibility rule is:

**Visible provider buttons = application-enabled providers ∩ providers
with confirmed links for the catalog item ∩ the user's display
preference/account connections.**

For the "show all available providers" preference, personal account
connections do not filter public links. For the "show only connected
providers" preference, the user's connected-provider set is an
additional filter.

MusicHub should supply provider metadata needed to render the correct
button/icon and URL. The reusable UI must not assume that every song has
the same providers.

### 8.1 Domain independence

MusicHub must not hardcode RockPedia's `SongId` or depend on RockPedia
domain entities. Any cross-application lookup contract must use a
generic consumer-owned reference, such as application key + entity
type + entity ID, or accept already-resolved provider links from the
consumer.

Because RockPedia initially owns confirmed catalog associations, the
exact lookup and component data flow must preserve that ownership. This
is an open design detail to settle before implementation.

------------------------------------------------------------------------

## 9. RockPedia direct-search workflow

RockPedia administrators should have a simple direct-search feature that
does not require AI.

A typical workflow:

1.  Administrator opens an Artist, Title or Song/track entry in
    RockPedia.
2.  Administrator invokes a direct provider search.
3.  RockPedia calls the MusicHub Discovery API.
4.  MusicHub searches the application's enabled providers and returns
    normalized candidates.
5.  RockPedia displays results in a checklist.
6.  Administrator selects one or more candidates.
7.  Administrator chooses to import/save the selected results.
8.  RockPedia validates the selection, checks duplicates and persists
    the approved catalog data and/or provider associations.

Nothing should be imported or confirmed merely because MusicHub returned
a search result. The administrator explicitly selects and saves.

The exact import behavior will depend on the target RockPedia entity and
must preserve RockPedia's catalog validation and editorial rules.

------------------------------------------------------------------------

## 10. AI roadmap boundary

AI is not part of MusicHub's initial implementation.

Initial phase: - Deterministic provider integrations. - Search and
detail retrieval API. - Normalization. - Application provider
configuration. - Optional user connection awareness. - Reusable client
and UI components.

Future possibility: - MusicHub-native AI agents for intelligent
matching, metadata enrichment, duplicate detection or automated
discovery.

Any future MusicHub AI capability is optional and separately scoped. It
must not be a prerequisite for the core API.

RockPedia's existing AI agents remain RockPedia-specific and continue to
use AI-Gateway. MusicHub must not absorb or relocate those agents as
part of its foundation.

------------------------------------------------------------------------

## 11. Reusable consumer integration

The intended reusable packages are:

-   **MusicHub.Client:** typed .NET API client, request/response
    contracts and consumer integration support.
-   **MusicHub.Blazor:** reusable Blazor components, potentially
    including a provider-link/button component.

A user-facing component should render the provider buttons applicable to
the current catalog item, rather than requiring the consumer to hardcode
the providers.

The component's final contract and data flow remain open until the
ownership boundary for confirmed provider associations is settled.

Administrative search UI may be implemented by the consumer application
using MusicHub.Client. Search and import functionality must be protected
by the consumer's own authorization rules; ordinary users should not
receive administrator discovery/import controls by default.

------------------------------------------------------------------------

## 12. Security and operational requirements

The design should address:

-   Consumer application authentication and authorization.
-   Separation of application credentials from user-delegated tokens.
-   Secret isolation and an explicitly chosen credential-management
    boundary. Do not assume the current Auth-Gateway OIDC provider
    registry manages MusicHub API credentials or user-delegated tokens
    for Other Providers.
-   Provider endpoint validation and SSRF prevention.
-   Timeouts, retries, rate limits and quotas.
-   Provider-specific failure handling.
-   Auditability of provider configuration changes.
-   Diagnostics without leaking credentials or personal tokens.
-   API versioning and OpenAPI documentation.
-   Data minimization for user-delegated access.

Exact policies and implementation details remain to be specified.

------------------------------------------------------------------------

## 13. Initial solution structure (proposal)

The accepted solution structure is recorded in ADR-0001. The following earlier proposal is retained for historical context only:

``` text
MusicHub/
├── src/
│   ├── MusicHub.Domain/
│   ├── MusicHub.Application/
│   ├── MusicHub.Infrastructure/
│   ├── MusicHub.Api/
│   ├── MusicHub.Web/
│   ├── MusicHub.Client/
│   ├── MusicHub.Blazor/
│   ├── MusicHub.Providers.Abstractions/
│   └── MusicHub.AppHost/
├── tests/
│   ├── MusicHub.UnitTests/
│   ├── MusicHub.IntegrationTests/
│   └── MusicHub.ArchitectureTests/
├── docs/
└── MusicHub.sln
```

Do not treat this layout as approved until it has been compared with the
actual RockPedia solution structure and conventions.

------------------------------------------------------------------------

## 14. Decisions confirmed so far

1.  MusicHub is an independent reusable service, initially consumed by
    RockPedia.
2.  RockPedia remains the system of record for its own
    encyclopedia/catalog.
3.  MusicHub provides provider integration, search/discovery,
    normalization and provider metadata/URLs.
4.  MusicHub exposes discovery through an API.
5.  Conventional providers should be configurable without recompiling
    MusicHub wherever feasible.
6.  Application-level provider enablement is managed by MusicHub and
    declared by each consumer as a provider list, following the
    Auth-Gateway convention.
7.  Provider availability varies by catalog item; different songs can
    have different provider links.
8.  Users may connect some provider accounts and not others.
9.  Users can choose to see all available links or only links for
    connected providers.
10. Public links should not require personal OAuth where the provider
    supports public access.
11. Auth-Gateway is the central identity provider for consumer applications
    and is intended to manage Other Provider credentials/authorization and
    user-delegated token lifecycle through separate capability contracts.
12. RockPedia administrators need direct, non-AI search with checklist
    selection and explicit import/save.
13. RockPedia's AI agents remain RockPedia-specific and use AI-Gateway.
14. MusicHub's initial core is AI-independent; MusicHub-native AI agents
    may be considered in the future.
15. MusicHub must not hardcode RockPedia domain identifiers or depend on
    its catalog model.
16. The technology baseline should follow RockPedia: .NET 11, Clean
    Architecture, Vertical Slices, Blazor, MudBlazor, PostgreSQL,
    Docker, Aspire and OpenAPI; avoid JavaScript.
17. The GitHub repository must use `master` as its default and canonical
    branch.

------------------------------------------------------------------------

## 15. Open decisions and validation items

These items are not yet approved requirements:

1.  Initial GitHub repository settings and branch protection policy. Public visibility is complete and verified; branch protection policy remains open.
2.  Exact solution/project layout after comparing with RockPedia.
3.  Exact API routes, request/response schemas, pagination and API
    versioning.
4.  Exact provider capability taxonomy and provider configuration
    schema.
5.  Which providers are supported initially, after validating APIs,
    terms and access requirements.
6.  How Auth-Gateway exposes application-level provider credentials to
    MusicHub, and how delegated user connections are requested/consumed.
7.  Whether generic provider-link associations are stored in MusicHub
    keyed by consumer references, or whether MusicHub only returns
    provider metadata while each consumer stores and resolves its own
    confirmed associations. The initial ownership principle is that
    RockPedia stores its own confirmed associations.
8.  The final contract and data flow for MusicHub.Blazor provider-link
    components.
9.  Exact import semantics for each RockPedia target entity.
10. Caching, retention, quotas, rate limiting and provider
    refresh/verification policies.
11. Audit, observability and operational administration details.
12. Whether custom provider adapters are loaded as assemblies,
    registered statically, or implemented through another extension
    mechanism.
13. Whether and when MusicHub-native AI capabilities are prioritized.

------------------------------------------------------------------------

## 16. Repository preparation

Repository preparation and initial documentation are complete. The `master` branch is the default branch. The repository is public (verified 2026-12-17), and the MIT license is committed in `LICENSE`. A pre-publication review of the tracked files and available commit history found documentation only and no obvious credentials or private runtime configuration. Existing commit author metadata includes an email address and is publicly visible. Continue updating this document whenever an architectural decision changes or is approved.

**This document is the initial consolidated baseline, not a claim that
every proposed detail has been finalized.**

## 17. Repository publication decision

- Public visibility was applied by the owner and verified through GitHub repository metadata on 2026-12-17.
- The MIT License was approved and added as `LICENSE` (commit `0184bc863fa04d1bc4da759cbc7554c83ebffc84`).
- The existing Git history includes author email metadata. Making the repository public will expose that metadata as well as the commit history.
- The current tracked tree contains documentation only; the reviewed files did not reveal API keys, passwords, tokens or private runtime configuration.
- The initial architecture is accepted in ADR-0001. The README and project memory must describe this state accurately.
- GitHub repository metadata confirms `visibility: public` and `default_branch: master`.


## Auth-Gateway as a central identity and provider platform — 2026-12-17

The owner confirmed that any application requiring authentication should
be able to register with Auth-Gateway and use it as its central identity
provider. Auth-Gateway federates upstream authentication through Identity
Providers and issues its own downstream tokens to consumer applications.

The two top-level provider categories are Identity Providers and Other
Providers. Other Providers means every external provider that is not an
Identity Provider; music services are one example, not a separate top-level
category. A future first-party API that authenticates people is an Identity
Provider; a business API consumed by applications is an Other Provider,
even when it uses OAuth.

For MusicHub, keep application-level provider credentials distinct from
user-delegated provider account authorization. Neither should be
conflated with consumer application login or upstream OIDC federation.
The generalized provider model, explicit consumer grants, credential
custody and token contracts remain open for joint design. The Auth-Gateway
OIDC registry must not be reused as the MusicHub Other Providers registry.
