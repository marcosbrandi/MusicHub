# MusicHub — Project Memory

**Canonical repository:** https://github.com/marcosbrandi/MusicHub  
**Default/canonical branch:** `master`  
**Status:** Public repository; MIT-licensed; scaffold committed; GitHub Actions restore/build/test passed; local Docker/Aspire validation pending  
**Last reconciled:** 2026-12-17

## 1. Repository state

- Repository: GitHub repository `marcosbrandi/MusicHub`; public visibility verified through GitHub repository metadata on 2026-12-17.
- Default branch: `master` (verified through GitHub repository metadata).
- Branches observed during initial setup: `master` and `main`; `master` is canonical. Do not delete `main` without explicit authorization.
- Initial README commit: `2a3d3996c1c1b9dc8e78b6c48c992cac46c0fb88`.
- Initial documentation foundation was added to `master` in subsequent commits.
- Architecture decision ADR-0001 was added on 2026-12-17.
- Public visibility was applied by the owner and verified on 2026-12-17. The repository is now public.
- MIT was approved and added as `LICENSE` in commit `0184bc863fa04d1bc4da759cbc7554c83ebffc84`; README license reference updated in `7ff72e1383c74b57da7c0e68445def7066fa24cb`.
- Foundation publication notes updated in `391dcd5f263adebd99974950372ca13c95513fd2`.
- Pre-publication review of the initial tracked files/history found no obvious credentials or private runtime configuration. Existing commit author metadata includes an email address and is public.
- Initial scaffold commits: 4e2a973 (solution baseline), 7b5ab85 (core/API projects), 43e687b (Blazor shell), f4bbb34 (AppHost/test projects), da94b7e (markers/error page), c5a1764 (smoke tests/development guide), f9f95ef (marker syntax correction), 8b4522f (Aspire .NET project integration), 29739ea (CI workflow), ad4a176 (README status), f2b6df8 (memory reconciliation), ba2eb54 (CI reconciliation), 5f83444 (Blazor layout correction), a9d42f9 (memory reconciliation), d1ae73d (CI diagnosis reconciliation).

The latest verified CI-tested commit is d1ae73d08a3319df864f863b00fa73137b258758. Subsequent documentation-only proposal updates are recorded separately and trigger their own CI runs. Initial CI runs failed during Build because MainLayout lacked LayoutComponentBase inheritance; this was corrected in commit 5f83444. GitHub Actions run #7 for d1ae73d completed successfully on 2026-12-17: Restore, Build and Test all passed. This validates the repository on GitHub-hosted Ubuntu/.NET 11 CI. No local build, Docker run or Aspire topology validation has been performed; the scaffold is not yet production-ready.

## 2. Product and architecture authority

The consolidated baseline is [Foundation](docs/architecture/foundation.md). The accepted initial solution structure is recorded in [ADR-0001](docs/decisions/ADR-0001-initial-solution-architecture.md).

Confirmed boundaries include:

- MusicHub is an independent, reusable provider integration and discovery service.
- RockPedia is the initial consumer, not a dependency or domain authority for MusicHub.
- RockPedia owns its catalog and initially owns confirmed links/associations to external provider recordings.
- MusicHub exposes deterministic provider discovery and normalized provider metadata.
- MusicHub is not a streaming/playback service.
- The initial core is AI-independent and must not depend on AI-Gateway.
- Auth-Gateway is the central authority for application identity, OAuth authorization and token lifecycle.
- Application-level provider enablement is separate from user-delegated provider account connections.
- Provider links vary per catalog item; consumer UI must not assume every item has the same providers.
- Discovery candidates are not confirmed associations. Consumer applications explicitly select and persist approved matches.

## 3. Technology baseline

- .NET 11 / C# 15
- Clean Architecture + Vertical Slices
- Blazor + MudBlazor
- PostgreSQL
- Docker + .NET Aspire for development
- OpenAPI
- No JavaScript unless a genuine Blazor/.NET limitation requires an explicitly justified exception

The accepted solution uses `.slnx`, root-level `Directory.Build.props`, pinned SDK via `global.json`, `src/` and `tests/`, and documentation under `docs/architecture`, `docs/decisions` and `docs/development`.

## 4. Accepted initial project map

- `MusicHub.Domain`
- `MusicHub.Application`
- `MusicHub.Infrastructure`
- `MusicHub.Contracts`
- `MusicHub.Api`
- `MusicHub.Client`
- `MusicHub.Blazor`
- `MusicHub.Web`
- `MusicHub.AppHost`

Initial tests: Domain, Application, Infrastructure, API and Architecture test projects.

The initial architecture is a modular monolith. No project per provider, no separate provider-abstractions project, no worker process and no microservices. Introduce new boundaries only when a concrete dependency, deployment, distribution or versioning requirement justifies them.

## 5. Cross-project dependencies

- **Auth-Gateway:** the strategic direction is a flexible, multi-category external-provider platform. Identity Providers (existing OIDC federation) and Other Providers (every non-identity external service, including music, payments, storage and arbitrary APIs) may share provider registration/configuration, secure credential management, enablement, lifecycle, auditing and diagnostics, while retaining category-specific adapters, protocols and authorization flows. For MusicHub, application-level provider credentials and user-delegated music account connections are distinct capabilities and both must remain separate from consumer application login and upstream OIDC federation. The existing OIDC registry and per-client identity-provider allowlist are not themselves the MusicHub music-provider registry. This direction is agreed, but the generic model and cross-project contracts are not yet designed or implemented. Consult Auth-Gateway's live `PROJECT_MEMORY.md` before shared-contract changes.
- **RockPedia:** first consumer; owns catalog records and confirmed provider associations. Consult its live `PROJECT_MEMORY.md` before changing consumer integration contracts.
- **AI-Gateway:** no initial MusicHub core dependency. Future AI capability, if ever approved, must be optional and separately scoped.

## 6. Implementation status

| Area | Status |
|---|---|
| Repository created | Complete |
| `master` set as default branch | Verified |
| Foundation document | Added |
| Solution structure | Accepted in ADR-0001 |
| README | Updated to reflect accepted architecture and implementation status |
| Repository instructions | Initial `AGENTS.md` added |
| Persistent project memory | Initialized and reconciled |
| Solution and projects | Scaffolded |
| API contracts/routes | Open design |
| Provider capability taxonomy | Open design |
| Provider configuration schema | Open design |
| Initial provider selection | Requires official API/terms validation |
| Auth-Gateway integration contract | Requires cross-project verification |
| CI build/test workflow | Passed on GitHub Actions run #7 (Restore, Build, Test) for d1ae73d |
| Docker/Aspire scaffold | Scaffolded; local validation pending |

## 7. Remaining design and validation gates

Do not silently decide:

- Discovery API routes, contracts, pagination and versioning.
- Provider capability taxonomy and configuration schema.
- Initial provider set and supported capabilities for each provider.
- Auth-Gateway credential and delegated-authorization integration details.
- Ownership/storage of generic provider-link associations versus consumer-owned associations.
- Final `MusicHub.Blazor` component contract and data flow.
- Caching, quotas, refresh policies, audit and observability.
- Custom adapter loading/extension strategy.
- Blazor hosting model and shared cross-project deployment topology.
- Production hosting, CI/CD deployment and production migrations.

## 8. Next steps

1. Review and approve/revise the provider-grouped response recommendation and route/DTO shape in [discovery-api-proposal.md](docs/architecture/discovery-api-proposal.md); it remains a proposal.
2. Design the separate boundary for application-level music API credentials and optional user-delegated music OAuth; current Auth-Gateway OIDC federation does not provide these generically.
3. Finalize Discovery DTOs, pagination and capability semantics before implementing endpoints.
4. Validate official provider APIs and terms before selecting live integrations.
5. Run local restore/build/test, then validate Docker + Aspire topology and API/Web endpoints.

## 9. Current Discovery API design

- `docs/architecture/discovery-api-proposal.md` is a working proposal only, not an accepted ADR or stable public contract.
- It proposes versioned artist/release/track search routes, an effective-provider endpoint, normalized provider-grouped results, provider-specific opaque continuation tokens and partial-failure reporting. Provider-grouped responses are the recommended shape because they preserve provenance, independent pagination and provider-level failure status; consumer UIs can flatten them locally. Entity-specific Artist/Release/Track DTOs are recommended over a single oversized result DTO. These recommendations remain unapproved.
- No provider has been selected and no live adapter is implemented.
- Cross-project review on 2026-12-17 found that current Auth-Gateway master supports upstream OIDC identity federation, not generic music catalog API credentials or user-delegated music OAuth token custody. MusicHub must not reuse Auth-Gateway's OIDC provider registry/client allowlist as its music-provider registry/configuration. A separate integration capability and contract must be designed before implementation.
- Discovery candidates remain unconfirmed; consumer applications own approval and persistence of catalog associations.

## 10. Public-release status

- Public visibility was applied by the owner and verified through GitHub repository metadata on 2026-12-17.
- MIT license is committed as `LICENSE`.
- Existing commit author metadata includes an email address; publication exposes it. Do not rewrite history without explicit authorization.
- Re-run the content/history review if additional files are added before publication.
- Repository metadata currently reports `visibility: public` and `default_branch: master`.

## 11. Update protocol

For every substantive change:
- Update this file on the branch where the work occurs.
- Record exact branch and commit SHA.
- Distinguish proposed, implemented, tested, merged and production-ready work.
- Record relevant CI evidence against the exact SHA.
- Preserve open decisions and cross-project impacts.
- Reconcile branch status rather than overwriting still-relevant work from another branch.


## Auth-Gateway multi-category provider direction — 2026-12-17

The owner clarified that Auth-Gateway may support both identity providers
and music providers, and is not conceptually restricted to OIDC identity
federation. The agreed direction is a flexible provider platform with
shared management infrastructure and category-specific adapters and
protocols. Additional provider categories may be supported in the future.

For MusicHub, distinguish application-level API credentials from
user-delegated provider account authorization. Both are separate from
consumer application login and upstream identity federation. This is an
architecture direction only: the shared provider model, APIs, security
boundaries and implementation plan remain to be designed. No Auth-Gateway
or MusicHub runtime capability was implemented by this decision.


## Auth-Gateway integration preparation — 2026-12-17

- Added `docs/architecture/auth-gateway-integration.md` as the proposed integration boundary for the future Auth-Gateway **Other Providers** capability.
- MusicHub remains independently operable and does not depend on the capability until Auth-Gateway publishes a reviewed, versioned contract.
- The future Application port and Infrastructure adapter are deliberately not implemented yet: credential custody, broker-versus-token delivery, consumer grants and user-delegated flows must be agreed before defining concrete interfaces or DTOs.
- Application-level credentials and user-delegated provider connections are distinct. Auth-Gateway is expected to own secure credential custody/authorization; MusicHub executes music API calls, normalizes responses and provides Discovery.
- No Auth-Gateway code, phase or PR was changed as part of this MusicHub work.


## Discovery API contract review — 2026-12-17

- Began a focused review branch `design/discovery-api-contract-review` from master commit `9b635d48691d01b3f58b5f672857c3e20d457d93`.
- Expanded `docs/architecture/discovery-api-proposal.md` with candidate normalized fields for Artist/Title-or-Release/Track results, provider outcome semantics, pagination/validation recommendations, HTTP-versus-provider error handling and the consumer-authentication boundary.
- These additions are recommendations for owner review only. They do not approve the public API contract or authorize endpoint/DTO implementation.
- The Release naming/route decision is approved. Remaining contract details are captured as consolidated recommendations in the proposal; they still require owner approval. Auth-Gateway consumer authentication contract and provider API/terms validation remain separate gates.
- Current master scaffold remains marker-only for discovery; no live provider adapter or discovery endpoint was added.
- Master CI run #16 passed for commit `9b635d48691d01b3f58b5f672857c3e20d457d93`. This is not validation of this design branch.


## Discovery API naming decision — 2026-12-17

- The project owner approved `Release` as the public MusicHub concept for provider catalog objects such as albums, EPs and singles.
- Use `releases` in plural route/collection names; the search route is `POST /api/v1/discovery/releases/search`.
- This is independent of RockPedia's `Title` domain model; do not import or rename RockPedia terminology into MusicHub.
- Recorded in the Discovery API proposal on `design/discovery-api-contract-review` / PR #3. This approval is limited to public entity/route naming; remaining DTO fields, status/error taxonomy, pagination limits, authentication contract and provider validation remain under review. No Discovery endpoint or DTO implementation is authorized by this naming decision alone.


## Discovery API contract recommendations — 2026-12-17

- Consolidated the proposed first-contract baseline in docs/architecture/discovery-api-proposal.md on design/discovery-api-contract-review.
- Recommendations (not yet approved): provider-grouped results; separate Artist/Release/Track request and result DTOs; provider statuses succeeded, unsupported, rateLimited, temporarilyUnavailable and failed; page size default 20 / maximum 50; opaque per-provider continuation tokens with 15-minute expiry; generic 403 for explicitly requested unavailable providers; HTTP 200 with empty results when no providers are eligible; provider detail lookup deferred from MVP.
- These are recommendations only. No endpoint, DTO, authentication handler, persistence or provider adapter was implemented. The consumer authentication contract and real-provider API/terms validation remain open gates.


## Discovery API contract approval and first implementation — 2026-12-17

- The owner explicitly approved the consolidated Discovery API recommendations in section 11 of docs/architecture/discovery-api-proposal.md. This approval supersedes earlier awaiting-owner-approval notes on the branch.
- Accepted baseline: provider-grouped independent outcomes; typed Artist/Release/Track request and result DTOs; statuses succeeded, unsupported, rateLimited, temporarilyUnavailable and failed; sanitized provider errors; default page size 20 / maximum 50; opaque integrity-protected provider continuation tokens scoped to consumer/operation/normalized query-context/effective provider set with 15-minute expiry; generic HTTP 403 provider_not_available; HTTP 200 empty results when no eligible providers; provider detail lookup deferred; HTTP 400/401/429/5xx boundary as documented.
- First implementation work is on branch design/discovery-api-contract-review and PR #3, extending the earlier design-only PR into the first Release search vertical slice. Master remains unchanged; PR #3 has not been merged.
- Added public Contracts for Artist, Release and Track search DTOs and provider-grouped responses; Application Release search port/orchestrator; validation and independent provider outcomes; Infrastructure Data Protection continuation token implementation and a default deny-all provider access policy; protected API endpoint POST /api/v1/discovery/releases/search; closed-by-default consumer authentication placeholder pending the reviewed Auth-Gateway contract; application tests.
- The default provider access policy deliberately returns no eligible providers until a reviewed provider grant/configuration source is wired. No real provider adapter, credentials, Auth-Gateway code, or AI-Gateway dependency is introduced.
- Artist and Track contracts exist, but their use cases/endpoints are not yet implemented.
- GitHub Actions CI run #33 for branch head a79d81fdde19b87eda900c543cb5026a3b2fff55 completed Restore, Build and Test successfully (the workflow was still completing its final checkout cleanup at the last status read). The tested code/test commit 433a6eba454cb73279ab22b72835bbb4344eec0d also passed Restore, Build and Test in run #32. No local build, Docker or Aspire validation has been performed.


## Provider Registry foundation — 2026-12-17

This section supersedes earlier status statements above that described the Discovery API as unapproved/unimplemented and provider configuration as wholly open. Earlier sections are retained as historical decision chronology.

- New branch: `design/provider-registry-foundation`, based on PR #3 head commit `2b995c83a4f70cde83a307c0ee72d92f37a0884a`. PR #3 remains open/Draft and unchanged by this branch.
- The Provider Registry foundation is being developed in Draft PR #4; master remains unchanged.
- Added `docs/architecture/provider-registry.md` as the initial registry and grant model.
- Added Contracts `ProviderSummary` and `ProviderCatalogResponse`.
- Added Application `IProviderRegistry` and capability constants: `artists.search`, `releases.search`, `tracks.search`.
- Added configuration-backed Infrastructure registry using `IOptionsMonitor`. It intersects global provider enablement, declared capabilities and explicit application grants; grants can be scoped to individual capabilities.
- Added startup configuration validation for duplicate/malformed provider keys, unsupported or duplicate capabilities, non-HTTPS websites, duplicate consumer grants, unknown provider references and capabilities not declared by a provider.
- Added authenticated `GET /api/v1/providers`, returning only providers and capabilities granted to the authenticated consumer. The Release search use case now requests the `releases.search` capability from the same grant source.
- Default `src/MusicHub.Api/appsettings.json` contains empty provider and grant arrays. No real provider is enabled or granted.
- The consumer authentication scheme remains closed by default pending a reviewed Auth-Gateway contract. No Auth-Gateway or AI-Gateway code was changed.
- This is a configuration-managed registry foundation, not yet an admin CRUD UI or PostgreSQL-backed management subsystem. Persistent administrative management, audit history and UI require a separately reviewed persistence and authorization design.
- The configuration contains provider metadata/capabilities/grants only; no secrets, provider tokens, arbitrary endpoint mappings or external credentials.
- Tests added for grant filtering, capability scoping, consumer isolation and invalid configuration. GitHub Actions CI for the PR #4 head has not yet been reconciled. Do not claim CI/local/Docker/Aspire validation until verified.


## Provider Registry persistence and administration proposal — 2026-12-17

- New branch: design/provider-registry-persistence-admin, based on PR #4 head 4d01b07036b053d066b0d062a71f1c4dc9310bab. This work is a documentation-only design proposal in Draft PR #5; PRs #3 and #4 remain open and unchanged, and master remains unchanged.
- Added docs/architecture/provider-registry-persistence-admin.md. It proposes a PostgreSQL logical model with ProviderDefinition, ProviderCapability, ApplicationProviderGrant, ApplicationProviderGrantCapability and append-only ProviderRegistryAuditEntry records.
- The proposal requires provider keys to be immutable, capability keys to come from the application/runtime-supported vocabulary, grants to be capability-scoped, and effective access to intersect provider enablement, declarations, application grants and runtime adapter availability.
- Administrative changes and sanitized audit entries must commit atomically. Audit data must exclude credentials, tokens, authorization headers and raw provider payloads. Use optimistic concurrency; prefer disable/revoke over destructive deletion.
- Administrative authorization must rely on a trusted validated principal or reviewed server-side authorization decision. Caller-supplied ConsumerId/IsAdmin/role/permission is never authoritative. No production admin write endpoint may be exposed while consumer/admin authentication remains closed or the Auth-Gateway contract is unreviewed.
- Provider secrets and user-delegated OAuth tokens remain outside the registry tables. No Auth-Gateway code or contract was changed; no AI-Gateway dependency was introduced.
- Candidate admin routes are explicitly proposals, not approved API contracts. The MudBlazor admin UI is also future work and is not a security boundary; all API operations must enforce authorization independently.
- The design identifies an explicit configuration-to-PostgreSQL source transition as a prerequisite; configuration and database grants must not be silently merged.
- CI run #35 (GitHub Actions run ID 50140802955) for PR #4 head 4d01b07036b053d066b0d062a71f1c4dc9310bab completed successfully: Restore, Build and Test passed. This does not validate the new documentation-only PR #5. No local build, Docker or Aspire run is claimed.
- Next gate: owner review of the persistence model, authorization boundary, capability governance, migration/seed strategy and configuration transition. Do not implement database CRUD/admin UI until those decisions and the trusted authorization contract are resolved.

- Design refinement: grants should reference an internal immutable ConsumerApplicationId, not a bare/unqualified client_id. A ConsumerApplication identity binding must be scoped by trusted issuer/authority plus exact application/client identifier after the Auth-Gateway contract is reviewed. The effective consumer application is resolved server-side from the validated principal; caller-supplied IDs never authorize access. This is a proposed model only and does not assume Auth-Gateway claim names or token semantics.
- Repository review confirmed the existing Application boundary is reusable: IProviderRegistry and IConsumerProviderAccess are already consumed by Discovery, while ConfiguredProviderRegistry is Infrastructure-only. PostgreSQL can replace the implementation behind these ports without coupling Discovery handlers to EF Core. The current code does not yet verify runtime adapter registration; future effective availability must also include code-registered adapter support.
- PR #5 has no associated pull_request workflow run for head f95ed8a4ab1f10cf4160743ad1103e1bea04fe9b; the documentation change did not trigger CI. No CI success is claimed for PR #5.


## PostgreSQL Provider Registry persistence model — 2026-12-17

- New branch `feature/provider-registry-postgres`, based on Draft PR #5 head `baff3505aef11a5a1d1dd92e598cf74ba49eed19`; intended as Draft PR #6 stacked on PR #5. PRs #3–#5 remain open and unmerged; master is unchanged.
- Added central package version `Npgsql.EntityFrameworkCore.PostgreSQL` 11.0.0 and referenced it from MusicHub.Infrastructure.
- Added EF Core persistence entities and mappings for ProviderDefinition, ProviderCapability, ConsumerApplication, ApplicationProviderGrant, ApplicationProviderGrantCapability and ProviderRegistryAuditEntry.
- Mappings include unique provider keys and capability/grant indexes, restrictive foreign keys, application-managed Version concurrency tokens and PostgreSQL jsonb audit changes.
- Added `AddMusicHubPersistence(connectionString)` registration extension and Infrastructure model tests for table mappings, concurrency metadata and jsonb mapping.
- This is a persistence-model foundation only. No EF Core migration, schema creation, seed, PostgreSQL repository implementation, runtime DI cutover, admin endpoints, audit mutation workflow or MudBlazor UI is included yet.
- Important architecture constraint: grants reference internal immutable ConsumerApplication IDs, but no trusted issuer/client identity binding is implemented. The current provisional `client_id`/`NameIdentifier` extraction is not an approved Auth-Gateway contract. Therefore the DB-backed implementation is not wired behind `IProviderRegistry`/`IConsumerProviderAccess`; configuration remains the active registry source until the identity contract and source transition are reviewed.
- No local build, Docker or Aspire run is claimed. CI status must be checked against the exact PR #6 head after opening the PR.
- Next step: verify GitHub Actions CI for PR #6, resolve any compile/test failures, then generate and validate EF Core migrations before considering runtime database wiring. Do not modify Auth-Gateway or AI-Gateway.
