# MusicHub — Project Memory

**Canonical repository:** https://github.com/marcosbrandi/MusicHub  
**Default/canonical branch:** `master`  
**Status:** Public repository; MIT-licensed; initial scaffold and documentation governance integrated; PR #23 post-merge GitHub Actions Restore/Build/Test passed; PR #24 is an open documentation follow-up; local Docker/Aspire validation pending  
**Last reconciled:** 2026-12-24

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
| API contracts/routes | Initial Discovery API contract and Release search slice integrated into master; Artist and Track search slices remain pending |
| Provider capability taxonomy | Open design |
| Provider configuration schema | Open design |
| Initial provider selection | Requires official API/terms validation |
| Auth-Gateway integration contract | Requires cross-project verification |
| CI build/test workflow | Passed on GitHub Actions run #7 (Restore, Build, Test) for d1ae73d |
| Docker/Aspire scaffold | Scaffolded; local validation pending |

## 7. Remaining design and validation gates

Do not silently decide:

- Remaining Artist and Track search slices, OpenAPI publication and API compatibility validation.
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

1. The technical readiness review of [Draft PR #4](https://github.com/marcosbrandi/MusicHub/pull/4) is complete; await the owner's separate readiness/integration decision and preserve its Draft state.
2. Keep PR #5 Draft; its logical model is owner-approved. Review its documentation/validation evidence against the reconciled PR #4 base.
3. Review Draft PR #6 on exact head `55916d557821abfb9c820e2fe02ae05d94da0258`; exact-head CI run #51675695104 passed. No migration or runtime persistence work is authorized by that validation.
3. Design the separate boundary for application-level music API credentials and optional user-delegated music OAuth; current Auth-Gateway OIDC federation does not provide these generically.
4. Validate official provider APIs and terms before selecting live integrations.
5. Run local restore/build/test, then validate Docker + Aspire topology and API/Web endpoints.

## 9. Current Discovery API design

- The initial Discovery API contract was approved by the project owner on 2026-12-17 and is recorded in `docs/architecture/discovery-api-proposal.md`; it is no longer an unapproved proposal. The approved baseline uses provider-grouped outcomes, typed Artist/Release/Track contracts, provider-level statuses and sanitized errors, page size 20 (maximum 50), 15-minute opaque per-provider continuation tokens, generic HTTP 403 for explicitly requested unavailable providers, and HTTP 200 with an empty result collection when no providers are eligible.
- The Release search vertical slice was implemented on [PR #3](https://github.com/marcosbrandi/MusicHub/pull/3), branch `design/discovery-api-contract-review`, and subsequently integrated into `master` at merge commit `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`. It includes typed contracts, Application orchestration, provider access, validation, provider-level outcomes, protected continuation tokens, closed-by-default consumer authentication and the Release search endpoint.
- Continuation requests query only providers represented by the supplied token map. Providers without a continuation token are not restarted; they are complete or not safely resumable for that continuation cycle. An empty token map is treated as an initial search.
- The default provider-access implementation denies all providers. Consumer authentication remains closed by default until the reviewed Auth-Gateway consumer identity contract is available.
- Artist and Track DTOs are defined, but their search use cases/endpoints are later slices. No provider has been selected and no live adapter is implemented.
- Cross-project review on 2026-12-17 found that current Auth-Gateway master supports upstream OIDC identity federation, not generic music catalog API credentials or user-delegated music OAuth token custody. MusicHub must not reuse Auth-Gateway's OIDC provider registry/client allowlist as its music-provider registry/configuration. A separate integration capability and contract must be designed before production integration.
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

## Rockpedia ecosystem membership — owner-confirmed (2026-12-22)

This repository is an active component of the **Rockpedia ecosystem**. The
complete active component set is:

- **Rockpedia** — central catalog/product.
- **Auth-Gateway** — shared authentication component.
- **MusicHub** — reusable music-provider integration and discovery component.
- **AI-Gateway** — AI gateway component.
- **Sentinel** — marketplace-monitoring component.

This is an ecosystem-membership statement, not a claim that every component
has a direct runtime dependency on every other component. Each repository
retains its own product scope and authoritative project decisions; cross-repo
dependencies and integration contracts must be explicit and verified.

**Out of scope:** Forge is not part of the Rockpedia ecosystem or this
ecosystem-governance scope. A possible future adaptation of Forge to shared
practices would require a separate decision and does not make it a current
member. Historical/reference repositories RockLibV2, RockLib-V1, RockLibNew
and RockCatalog are not active ecosystem components.

When consulting or updating cross-repository context, use this exact
five-repository membership list. Do not infer membership from architectural
similarity, shared tooling, or historical lineage.


## Roadmap and progress governance — proposed in PR #11 (2026-12-23)

- The proposed canonical roadmap is `docs/project-roadmap.md`; the tracking issue is [#10](https://github.com/marcosbrandi/MusicHub/issues/10).
- The roadmap is reconciled against `master` at `e653c02fb7c4ac5ff5f362b206c60555bc30f051`; exact-SHA GitHub Actions CI run [#51439045966](https://github.com/marcosbrandi/MusicHub/actions/runs/51439045966) completed successfully.
- The reproducible baseline is 4 Completed, 0 Partial and 23 Pending criteria: 4 / 27 = 14.8%. Open Draft PRs #3–#6 are not counted as integrated progress.
- The proposed documentation set adds a project history and decision index, and maps the canonical records in `docs/governance/SHARED-GOVERNANCE.md`.
- This work remains proposed until PR #11 is merged and the required post-merge validation succeeds. No local Docker/Aspire, live-provider or production validation is claimed.

- The initial branch reconciliation commit is `d2e61758fc263d7310611c3211b85e9fbae1d550`; the branch also contains the current master history as a merge parent.
- The README was reorganized to the adopted documentation-standard section order in commit `bef3534d47a5d03d896d7f309733f3005c867545` on `docs/roadmap-2026-12-19`; the progress table remains synchronized with the roadmap.
- The canonical artifact mapping in `docs/governance/SHARED-GOVERNANCE.md` was clarified in commit `0c1ff5777f57edf4a26a80ae127b6f47f989cc18` on `docs/roadmap-2026-12-19` to remain accurate after the PR is integrated.


## Query-efficiency standard — proposed in PR #14 (2026-12-23)

- PR #14 proposes adding the repository-wide batch-query/no-N+1 standard to `AGENTS.md`, the contributor and engineering instruction source, rather than treating working memory as the policy source.
- The change is documentation-only. No runtime query optimization, performance measurement or repository-wide N+1 audit is claimed.
- The proposal is based on `master` at `e653c02fb7c4ac5ff5f362b206c60555bc30f051` and remains unintegrated until PR #14 is merged and the required post-merge validation succeeds.

- The initial branch reconciliation commit is `35fca01726ee238d11ba09b9c11898d3fda60bd4`; the branch also contains the current master history as a merge parent.


## Post-merge reconciliation — 2026-12-24

This section supersedes the earlier proposal-status statements for PRs #11 and #14 above.

- PR #11 is merged into `master` at exact commit `30a314af85cda4ae370dbccaf4b12795f61d085d`. The required post-merge GitHub Actions CI run [#51625036669](https://github.com/marcosbrandi/MusicHub/actions/runs/51625036669) succeeded on that exact SHA.
- PR #14 is merged into `master` at commit `b286039314ed704e22c2fac677d8c4c016bf02e2`. It adds repository instructions for batch queries and N+1 prevention only; no runtime audit, optimization or measurement is claimed.
- The canonical roadmap is `docs/project-roadmap.md`; tracking issue is [#10](https://github.com/marcosbrandi/MusicHub/issues/10). Current active progress remains 4/27 (14.8%); PRs #3–#6 remain open Draft proposals and are not integrated progress.
- Initial review comments have been recorded on PR #3 (token and API-boundary test coverage, pagination consistency, timeout classification and documentation status), PR #4 (effective provider availability must include registered adapters), and PR #6 (database constraints for grant capabilities and case-insensitive provider-key uniqueness; PR #5 approval remains a prerequisite).
- No Auth-Gateway or AI-Gateway repository was changed. No live provider, local Docker/Aspire topology, production authentication, database migration or production readiness is claimed.


## Post-merge reconciliation — 2026-12-24

- PR #22 is merged into `master` at exact commit `c905bf82027cb459d59b56591b3959204c745f99`.
- PR #22 pre-merge CI run #51626182120 succeeded on exact head `f8445a28c8366818cd4f48a963da299d5540e1c4`; post-merge CI run #51626565902 succeeded on exact merge commit `c905bf82027cb459d59b56591b3959204c745f99`.
- Canonical roadmap: `docs/project-roadmap.md`; progress baseline remains 4 Completed, 0 Partial, 23 Pending = 14.8%.
- PR #3 is merged into `master` at `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`; PRs #4–#6 remain open Draft proposals. Initial review findings for PR #4 and #6 remain tracked; PR #5 remains the owner-approval gate for the stacked persistence implementation PR #6.
- The end-to-end technical readiness review of PR #4 is complete; no blocking defect was identified in its configuration-backed registry foundation. The owner readiness/integration decision remains pending; PR #4 stays Draft.
- The CI evidence proves only the configured GitHub Actions Restore/Build/Test workflow. No local Docker/Aspire, live-provider, production authentication, database migration or production-readiness validation is claimed.
- No Auth-Gateway or AI-Gateway repository was changed by PR #22 or this reconciliation.


## Discovery API contract and implementation proposal — PR #3

- The project owner approved the consolidated initial Discovery API contract recommendations on 2026-12-17. The approved baseline is recorded in `docs/architecture/discovery-api-proposal.md`: provider-grouped independent outcomes; typed Artist/Release/Track contracts; statuses succeeded, unsupported, rateLimited, temporarilyUnavailable and failed; sanitized provider errors; page size 20/50; opaque per-provider continuation tokens scoped to consumer, operation, normalized query/context and provider set with 15-minute expiry; generic HTTP 403 for explicitly requested unavailable providers; HTTP 200 with empty results when no providers are eligible; and provider detail lookup deferred from MVP.
- The Release search vertical slice was proposed in [PR #3](https://github.com/marcosbrandi/MusicHub/pull/3), branch `design/discovery-api-contract-review`, and later integrated into `master` at `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`. It adds typed contracts, Application orchestration, Infrastructure Data Protection continuation tokens, deny-all provider-access default, closed-by-default consumer authentication boundary, the Release search endpoint and Application tests.
- The integrated slice still has no live provider adapter, provider credentials, production Auth-Gateway contract, provider grant registry, persistence, or AI-Gateway dependency. Artist and Track DTOs exist, but their use cases/endpoints remain later slices.
- Branch reconciliation was authorized on 2026-12-24. Before reconciliation, PR #3 head was `2b995c83a4f70cde83a307c0ee72d92f37a0884a`, current master was `38c23b500945dce9f4508b3d9cc665eada704466`, and merge base was `9b635d48691d01b3f58b5f672857c3e20d457d93`. The branch had 30 commits ahead and 41 behind. The reconciliation preserves the PR branch commits and current master history; it does not merge the PR.
- The five initial technical review findings were remediated: Data Protection token tests, consistent `HasMore` semantics, upstream timeout cancellation classification, API-boundary tests for 401/403/400/200, and corrected proposal-status wording. Final review then found and fixed the independent-provider continuation restart defect; see the final-review correction section below.
- Reconciliation commit: `981b893dea9b6a1fbf0ec7d98ec3e5b568a2ed9d`. Exact-head GitHub Actions CI run [#51632313156](https://github.com/marcosbrandi/MusicHub/actions/runs/51632313156) completed successfully (Restore, Build and Test). This validates the reconciled branch on GitHub-hosted CI only; no local Docker/Aspire, live-provider or production-readiness validation is claimed.


## PR #3 final-review pagination correction — 2026-12-24

- Final review found and corrected a continuation bug: when a request supplied a continuation token for one provider, the handler also restarted providers with no token. It now invokes only providers represented by a non-empty continuation-token map; empty maps remain initial searches.
- Regression test `ContinuesOnlyProvidersThatHaveContinuationTokens` verifies that a completed provider is not queried again while another provider advances.
- Implementation/test commit: `5921270b82bf9945a9422bb6b074a8239b7c88d7`. The approved proposal and roadmap were updated to make the behavior explicit.
- At the time of this historical entry, PR #3 remained Draft and unmerged. It was subsequently merged into `master` at `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`; exact-SHA post-merge CI run #109 succeeded.


## Provider Registry branch reconciliation — 2026-12-24

- Draft PR #4 remains open and unmerged. Its source branch `design/provider-registry-foundation` was updated by merging the then-current `master` history; no rebase or force-push was used.
- Reconciliation merge commit: `a6a21c72d600824afe6c90d3f36d5f82f5b27cf3`. Parents: prior PR #4 head `4d01b07036b053d066b0d062a71f1c4dc9310bab` and `master` `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`; common ancestor `2b995c83a4f70cde83a307c0ee72d92f37a0884a`.
- The reconciliation preserves current master implementation and its later Release-search correctness fixes, then reapplies the Provider Registry capability-scoped access integration and PR #4-only files.
- README continues to classify PR #4 as proposed, not an integrated master capability. Roadmap progress is unchanged because the PR remains open/Draft.
- The PR #4 review finding that effective provider availability must account for actually registered adapters remains an explicit technical review item; this reconciliation does not claim it is resolved.
- Exact-head CI run #111 on `793e728fe06ac625bb1bced1eb7e51d20d4f7601` exposed a stale API test double implementing the pre-capability interface signature. The test double was corrected in commit `9dd2b7d0fa6ccab601bf4fd7dec9c66c810880ec`.
- Exact-head GitHub Actions CI run #112 [succeeded](https://github.com/marcosbrandi/MusicHub/actions/runs/51664495704) on `9dd2b7d0fa6ccab601bf4fd7dec9c66c810880ec`: Restore, Build and Test all passed. The subsequent change to this memory record is documentation-only.
- No local build, Docker/Aspire execution, live-provider validation or production readiness is claimed.


## PR #4 runtime-adapter gate and identity review remediation — 2026-12-24

- Review finding resolved in code/test commit `769e86f16bd52eaf2b149b1e41e77eb39ad8ddfa`: introduced the shared `IProviderCapabilityAdapter` runtime contract. The Provider Registry and Release search handler consume the same registered adapter collection; the registry intersects global enablement, declared capabilities, consumer grants and registered adapter capabilities.
- A configured and granted provider without a matching runtime adapter is now omitted from `GET /api/v1/providers` and excluded from capability-scoped provider access. Release-search adapters expose `releases.search` through the shared capability contract.
- Added regression tests for a configured/granted provider with no registered adapter and for a provider whose registered adapter implements only a subset of its configured capabilities.
- The Provider Catalog endpoint now uses the shared `ConsumerIdentity.GetConsumerId` helper already used by Release search, eliminating duplicated claim resolution.
- Exact-head GitHub Actions CI [run #115](https://github.com/marcosbrandi/MusicHub/actions/runs/51665358482) succeeded on `769e86f16bd52eaf2b149b1e41e77eb39ad8ddfa`: Restore, Build and Test all passed.
- CI run #114 on the preceding implementation commit failed because test collection expressions could not initialize `IReadOnlySet<string>`; the test setup was corrected before run #115.
- PR #4 remains open and Draft, unmerged and excluded from roadmap progress. No change was made to `master`.
- No local Docker/Aspire, live-provider, Auth-Gateway integration or production-readiness validation is claimed.


## PR #4 executable capability contract correction — 2026-12-24

- Full review found that a generic `IProviderCapabilityAdapter` could declare `releases.search` without implementing the `IReleaseSearchProvider` contract consumed by `SearchReleasesHandler`. The registry could therefore advertise an operation that the handler could not execute.
- `ConfiguredProviderRegistry.GetRegisteredCapabilities` now derives the currently implemented `releases.search` capability only from registered `IReleaseSearchProvider` adapters. A generic capability declaration alone is insufficient. Future capabilities must be connected to their corresponding executable Application provider contract before being advertised.
- Added regression test `DoesNotAdvertiseReleaseSearchWhenOnlyGenericAdapterDeclaresTheCapability`; registry tests now use an executable fake Release-search adapter when verifying `releases.search`.
- Updated `docs/architecture/provider-registry.md` to make the executable capability boundary explicit.
- Code/test commit: `b3df87c978c9e1071af5fbd26fa93ffb0a518827`. Documentation commit and current PR head: `e74df450f20271d862444dd07057641896067485`.
- Exact-head GitHub Actions CI [run #119](https://github.com/marcosbrandi/MusicHub/actions/runs/51666576264) succeeded on `e74df450f20271d862444dd07057641896067485`: Restore, Build and Test all passed.
- PR #4 remains open and Draft, unmerged and excluded from roadmap progress. Its base is `master` at `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`; the branch is 32 commits ahead and 0 behind. No change was made to `master`.
- This remains a configuration-backed foundation: no live provider adapter is registered, provider/grant defaults remain empty, and consumer authentication remains closed by default. No local Docker/Aspire, live-provider, Auth-Gateway integration or production-readiness validation is claimed.


## PR #3 post-merge reconciliation — 2026-12-24

- PR #3 was merged into `master` at exact merge commit `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`.
- Required post-merge GitHub Actions CI [run #109](https://github.com/marcosbrandi/MusicHub/actions/runs/51645817177) succeeded on that exact merge SHA.
- This supersedes earlier status statements in this memory that described PR #3 as open/Draft and unintegrated.
- The current `README.md` and `docs/project-roadmap.md` still contain some pre-merge PR #3 proposal wording. This is a separate documentation-reconciliation item and is not being mixed into PR #4's provider-registry implementation scope.

## PR #4 provider catalog API integration tests — 2026-12-24

- Added `ProviderCatalogEndpointTests` for unauthenticated access (401), `client_id` consumer resolution, `NameIdentifier` fallback and authenticated principals without a consumer identity (401).
- Exact-head GitHub Actions CI [run #121](https://github.com/marcosbrandi/MusicHub/actions/runs/51666844593) succeeded on `f24140c320ba7acd7fe8a11fc39b4527d4fff303`: Restore, Build and Test all passed.
- Current PR #4 branch head at this validation: `f24140c320ba7acd7fe8a11fc39b4527d4fff303`; comparison against `master` `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f` is 37 commits ahead and 0 behind.
- PR #4 remains open and Draft, unmerged and excluded from roadmap progress. No change was made to `master`.
- No local Docker/Aspire, live-provider, production Auth-Gateway, database migration or production-readiness validation is claimed.


## PR #4 provider registry configuration validation hardening — 2026-12-24

- Startup validation now rejects provider website URLs containing embedded user-info credentials, preventing credentials from being returned through the consumer-facing provider catalog.
- Startup validation also returns an invalid result for null configuration roots, collections, entries and nested capability/grant collections instead of throwing null-reference exceptions during validation.
- Added regression tests for embedded website credentials and malformed/null configuration structures.
- Code/test commit: `e2f59a12b9278c24bf47ae58fab8c88fb8a4eb2d`; exact-head GitHub Actions CI [run #124](https://github.com/marcosbrandi/MusicHub/actions/runs/51667286506) succeeded: Restore, Build and Test.
- Documentation commit and current PR #4 head: `8d286097262f85c71eb34350b5f311c9bd30bf9f`; exact-head GitHub Actions CI [run #125](https://github.com/marcosbrandi/MusicHub/actions/runs/51667451545) succeeded: Restore, Build and Test.
- Current comparison against `master` `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`: 41 commits ahead, 0 behind. PR #4 remains open and Draft; `master` was not modified.
- No local Docker/Aspire, live-provider, production Auth-Gateway, database migration or production-readiness validation is claimed.


## PR #5 owner-approved persistence model and branch reconciliation — 2026-12-24

- The owner approved the logical model recorded in `docs/architecture/provider-registry-persistence-admin.md`. This approval is a design decision only; PR #5 remains Draft and no persistence schema, migration, runtime repository, administrative endpoint, authorization integration or UI has been implemented.
- Ownership: MusicHub owns its local operational provider registry, metadata, capability declarations, runtime adapter availability, application grants and effective availability. Auth-Gateway is expected to own future credential custody and user-delegated connections through its generic Other Providers capability. No shared canonical provider ID, DTO or unpublished Auth-Gateway contract is assumed.
- Grant-capability integrity: `ApplicationProviderGrantCapability` carries `GrantId`, `ProviderDefinitionId` and `CapabilityKey`; composite foreign keys tie it both to the grant/provider pair and to the provider/capability pair.
- Trusted identity: a child `ConsumerApplicationIdentityBinding` associates a consumer application with a trusted issuer/authority and exact external application identifier. Multiple bindings per application are supported; the issuer/application pair is unique and revocation is terminal. Claims, audiences and normalization remain gated on the versioned Auth-Gateway contract.
- Audit: the runtime database role may SELECT/INSERT audit entries but must not UPDATE/DELETE/TRUNCATE or own the table/schema. Migrations use a separate owner role. Each registry mutation and audit append share one transaction; audit failure rolls back the mutation. Snapshots are field-allowlisted and sanitized.
- Configuration cutover: PostgreSQL is the sole runtime authority after controlled import. Configuration is limited to idempotent insert-only bootstrap; conflicts fail rather than overwrite administrator data. No runtime overlay/reload or silent fallback is allowed. Rollback requires database restore or explicit export/reconciliation.
- Additional lifecycle rules: grants use one status (Enabled, Disabled, Revoked) with terminal Revoked state; subsequent authorization evaluations after a committed disable/revoke must observe it; already-authorized in-flight requests may complete. Candidate routes use `consumerApplicationId`.
- Branch reconciliation: commit [`d6659a173d35958c2775a3e16336be1e00a65ce6`](https://github.com/marcosbrandi/MusicHub/commit/d6659a173d35958c2775a3e16336be1e00a65ce6) merges the previous PR #5 head `baff3505aef11a5a1d1dd92e598cf74ba49eed19` with current PR #4 head `89ea2cdfc407e5761e7ca385048626f046b2c9bd`; it is a two-parent merge commit, not a rebase or force-push. PR #5 is now 6 commits ahead and 0 behind PR #4 at the time of reconciliation. PR #4 remains open Draft; neither PR was merged into master.
- PR #4 exact-head CI [run #51667635688](https://github.com/marcosbrandi/MusicHub/actions/runs/51667635688) succeeded on `89ea2cdfc407e5761e7ca385048626f046b2c9bd`. No CI success is claimed for the documentation-only PR #5 head until a run is verified.
- PR #3 is merged into `master` at `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`; post-merge CI [run #51645817177](https://github.com/marcosbrandi/MusicHub/actions/runs/51645817177) succeeded on that exact SHA.
- PR #6 remains Draft and must be re-reviewed against the approved model before it is eligible for integration. Its existing code/model is not automatically approved by PR #5 design approval.
- No changes were made to Auth-Gateway or AI-Gateway. No PostgreSQL migration, live provider, local Docker/Aspire, production authentication or production readiness is claimed.


## PR #5 documentation synchronization — 2026-12-24

- Updated the persistence/admin design to record the owner-approved logical model and its remaining implementation gates.
- Synchronized README status and documentation navigation, corrected the Discovery API status to reflect PR #3's merge, and updated the detailed roadmap and project history.
- The authoritative implementation branch remains `master` at `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`; exact-merge-SHA post-merge CI [run #51645817177](https://github.com/marcosbrandi/MusicHub/actions/runs/51645817177) succeeded.
- The PR #5 source branch before this memory refresh was `design/provider-registry-persistence-admin` at `e0b4450edb77c9917db2a7ec4d4d846cb54e15fa`; it compared 14 commits ahead and 0 behind PR #4's `89ea2cdfc407e5761e7ca385048626f046b2c9bd` head.
- PR #4 exact-head CI [run #51667635688](https://github.com/marcosbrandi/MusicHub/actions/runs/51667635688) succeeded. PR #5 remains documentation-only and no CI run is present for its current stacked head; no CI success is claimed for PR #5.
- The documentation changes do not alter the 4/27 (14.8%) integrated roadmap progress. PR #4, #5 and #6 remain Draft; no PR was merged into `master`.


## PR #6 branch reconciliation and approved-model EF updates — 2026-12-24

- The owner authorized reconciling PR #6 with the updated PR #5 base and implementing the approved model corrections, while keeping PR #6 Draft.
- Reconciliation commit [`9ec5ea926c5498815aacd32c1914541302217d8f`](https://github.com/marcosbrandi/MusicHub/commit/9ec5ea926c5498815aacd32c1914541302217d8f) has the former PR #6 head `eb412c28f393d3f3e978ae571498e214b0022ae3` as first parent and PR #5 head `d4b225e6039e8ea6b59c458a560a6f590d921b96` as second parent. This was a normal merge; no rebase or force-push. The branch compares 18 commits ahead and 0 behind PR #5.
- `ApplicationProviderGrantCapabilityEntity` now carries `ProviderDefinitionId`. EF Core declares composite FKs to the grant's (Id, ProviderDefinitionId) candidate key and provider capability's (ProviderDefinitionId, CapabilityKey) alternate key.
- Added `ConsumerApplicationIdentityBindingEntity` with ConsumerApplication FK, issuer authority, exact external application identifier, creation and nullable revocation timestamps. A partial unique index enforces one active binding per exact issuer/identifier pair while preserving revoked history. No Auth-Gateway claim/issuer normalization or runtime identity resolver is invented.
- Replaced grant `IsEnabled` + `RevokedAt` combination with `ApplicationProviderGrantStatus` (Enabled, Disabled, Revoked) and a check constraint that requires RevokedAt exactly for Revoked rows. The check validates row consistency; terminal state transition enforcement remains future command/trigger work.
- Provider keys are canonical lowercase by PostgreSQL check constraint and unique index. Application/API normalization and input validation remain future write-path responsibilities.
- Added model tests for mappings, composite FKs, active identity-binding uniqueness, grant status/check constraint, lowercase provider-key constraint, existing concurrency metadata and jsonb audit mapping.
- Audit append-only database privileges are not implemented by EF metadata. Future migration/deployment must use separate migration-owner and runtime roles; runtime must not own the table/schema or have UPDATE/DELETE/TRUNCATE. Actual PostgreSQL privilege and mutation/audit atomicity tests remain required.
- Concurrency tokens are metadata only: no write path increments versions or tests stale writes. No migrations, PostgreSQL integration tests, schema creation, seed, repository cutover, admin endpoint or UI is included.
- README and the architecture design now distinguish the owner-approved logical model (PR #5) from the EF model proposal (PR #6). PR #6 remains Draft; no merge into master is authorized.
- No Auth-Gateway or AI-Gateway repository changes were made. Integrated roadmap progress remains 4/27 (14.8%); open Draft work is not counted.


## PR #6 CI validation — 2026-12-24

- The first post-reconciliation CI run #51674930475 failed Restore because the merged Directory.Packages.props omitted central versions for Microsoft.AspNetCore.Mvc.Testing and YamlDotNet. Those entries were restored alongside Npgsql.EntityFrameworkCore.PostgreSQL 11.0.0.
- CI run #51675100566 then passed Restore and Build but exposed two test failures: EF Core's read-optimized IModel does not retain relational check-constraint metadata. The model tests were corrected to inspect context.GetService<IDesignTimeModel>().Model.
- CI run #51675282692 passed Restore, Build and Test on test-fix head e012e7d83f60e624fc1fbb233db643c0c67e5c19.
- Final exact model/workflow validation: CI [run #51675315933](https://github.com/marcosbrandi/MusicHub/actions/runs/51675315933) succeeded on source head [`857605d1a8f42aa5d76c3bb298fc463add573c0d`](https://github.com/marcosbrandi/MusicHub/commit/857605d1a8f42aa5d76c3bb298fc463add573c0d). Restore, Build and Test all passed; Build reported 0 warnings and 0 errors. Infrastructure tests passed 27/27.
- The CI workflow now also supports workflow_dispatch for a deliberate manual validation run. No migration, PostgreSQL integration test, runtime registry repository, admin endpoint, Auth-Gateway integration or production readiness is implied by CI.


## Final PR #6 exact-head CI — 2026-12-24

- After the documentation synchronization, PR #6 exact source head `f1e558104ee3fc60de386b8f44032895a2b59582` passed GitHub Actions CI [run #51675508825](https://github.com/marcosbrandi/MusicHub/actions/runs/51675508825).
- Restore, Build and Test all succeeded on that exact head. Build reported 0 warnings and 0 errors. Infrastructure tests passed 27/27.
- The successful exact-head CI supersedes the earlier intermediate failure records for final status; those records remain as useful remediation history.
- PR #6 was still open Draft at validation. Its branch was 27 commits ahead and 0 behind PR #5. No PR was merged into master.
- CI validates only the configured restore/build/test workflow and EF model metadata tests. Migrations, PostgreSQL integration, actual audit role privileges, mutation/audit transaction behavior, terminal revocation command enforcement, concurrency version increments, runtime repository/cutover and admin endpoints remain future gates.


## PR #4 readiness review and PR #6 exact-head CI — 2026-12-24

- Reviewed PR #4 exact head `89ea2cdfc407e5761e7ca385048626f046b2c9bd`, based on master `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`; branch comparison is 42 ahead, 0 behind. Exact-head CI [run #51667635688](https://github.com/marcosbrandi/MusicHub/actions/runs/51667635688) succeeded (Restore, Build and Test).
- The configuration-backed registry correctly intersects global enablement, declared capability, consumer grant and executable adapter support for the implemented Release-search capability. Configuration validation and provider-catalog API tests are present. No blocking defect was identified in this foundation review.
- A future identity integration gate remains: `ConsumerIdentity.GetConsumerId` falls back from `client_id` to `NameIdentifier`. The authentication handler remains closed by default; do not treat a user subject as a consumer-application identifier or enable production authentication until the versioned Auth-Gateway contract explicitly defines trusted application identity.
- PR #4 remains open Draft pending a separate owner readiness/integration decision. No review promotion or merge was performed.
- PR #6 exact source head `55916d557821abfb9c820e2fe02ae05d94da0258` passed CI [run #51675695104](https://github.com/marcosbrandi/MusicHub/actions/runs/51675695104): Restore, Build and Test. The branch is 30 commits ahead and 0 behind PR #5.
- PR #5 and PR #6 remain open Draft. No migration, live PostgreSQL schema, database-role enforcement, audit mutation path, runtime repository/cutover, admin endpoint/UI or production readiness is claimed. Integrated progress remains 4/27 (14.8%).
