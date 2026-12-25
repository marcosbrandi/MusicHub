# MusicHub — Project Roadmap

**Status:** Active project roadmap; reconciled against the authoritative implementation branch.  
**Last reconciliation:** 2026-12-25  
**Implementation branch:** `master`  
**Implementation SHA:** [`fb6bfdb0fa009855cebebf386c322161ebb3f6da`](https://github.com/marcosbrandi/MusicHub/commit/fb6bfdb0fa009855cebebf386c322161ebb3f6da)  
**Tracking issue:** [#10 — Project roadmap and progress tracking](https://github.com/marcosbrandi/MusicHub/issues/10)

## Purpose and ownership

MusicHub is an independent, reusable music-provider integration and deterministic discovery service. It is not a streaming or playback service. Rockpedia owns its catalog and confirmed provider associations; MusicHub returns normalized discovery candidates. The initial MusicHub core does not depend on AI-Gateway.

MusicHub owns this roadmap, its priorities, acceptance criteria and delivery decisions. Auth-Gateway and Rockpedia are independent integration partners. Their work is tracked as dependencies and contracts; this roadmap does not claim delivery by another repository.

## Progress calculation

Progress follows the adopted [Repo-Governance v1.5.0 project documentation standard](https://github.com/marcosbrandi/Repo-Governance/blob/40defd73fb4fbb11e5aa0f53969fd5989dab745b/docs/governance/PROJECT-DOCUMENTATION-STANDARD.md):

- **Completed — 1 point:** integrated into the authoritative implementation branch and passed the criterion's required validation.
- **Partial — 0.5 point:** a measurable part is demonstrated, but the full criterion is not satisfied; evidence and remaining work must be stated.
- **Pending — 0 points:** active work without a demonstrated partial result.
- Parked, deferred, cancelled and exploratory work is excluded from the active denominator.
- Every active criterion has equal weight. Overall progress is calculated directly across all active criteria, not by averaging phase percentages.
- A Draft/open PR is not integrated work. It may count as Partial only when a measurable part of a criterion is demonstrated and its branch/PR evidence is explicit.

**Current result: 8 / 27 = 29.6%.** Eight criteria are Completed, none are Partial and nineteen are Pending. The approved capability taxonomy and configuration-backed provider registry are now integrated and validated. Percentages measure completion of these acceptance criteria only, not code quality, production readiness or schedule.

## Progress overview

| Phase | Completed | Partial | Pending | Progress |
|---|---:|---:|---:|---:|
| 0 — Foundation and architecture | 4 | 0 | 0 | 100.0% |
| 1 — Discovery API and normalized contracts | 2 | 0 | 2 | 50.0% |
| 2 — Provider registry and application grants | 2 | 0 | 2 | 50.0% |
| 3 — Provider adapters | 0 | 0 | 4 | 0.0% |
| 4 — Reusable consumer integration | 0 | 0 | 4 | 0.0% |
| 5 — Auth-Gateway integration | 0 | 0 | 3 | 0.0% |
| 6 — Runtime, security and production operations | 0 | 0 | 4 | 0.0% |
| **Overall** | **8** | **0** | **19** | **29.6% (8 / 27)** |

## Phase 0 — Foundation and architecture

**Goal:** Establish the product boundary, accepted architecture, solution scaffold and automated baseline.

- [x] **0.1 Product scope and ownership boundaries documented.** Evidence: [foundation](architecture/foundation.md) on the reconciled `master` SHA.
- [x] **0.2 Modular-monolith architecture accepted.** Evidence: [ADR-0001](decisions/ADR-0001-initial-solution-architecture.md) and the accepted solution structure on the reconciled `master` SHA.
- [x] **0.3 Technology baseline and solution scaffold established.** Evidence: `.NET 11/C# 15`, `global.json`, `MusicHub.slnx`, `src/` and `tests/` projects on the reconciled `master` SHA.
- [x] **0.4 GitHub Actions restore/build/test baseline validated.** Evidence: [CI run #51439045966](https://github.com/marcosbrandi/MusicHub/actions/runs/51439045966), successful for exact `master` SHA [`e653c02fb7c4ac5ff5f362b206c60555bc30f051`](https://github.com/marcosbrandi/MusicHub/commit/e653c02fb7c4ac5ff5f362b206c60555bc30f051).

**Phase result:** 4 / 4 = 100.0%.

## Phase 1 — Discovery API and normalized contracts

**Goal:** Deliver a stable, versioned and deterministic Discovery API with provider-specific outcomes.

- [x] **1.1** Integrate and validate the approved Artist, Release and Track request/result contracts and capability semantics. Evidence: [`SearchContracts.cs`](../src/MusicHub.Contracts/Discovery/SearchContracts.cs), the integrated capability taxonomy and executable adapter mapping in [`ProviderRegistry`](architecture/provider-registry.md), and exact-merge-SHA CI [run #51794808712](https://github.com/marcosbrandi/MusicHub/actions/runs/51794808712).
- [x] **1.2** Integrate the Release search vertical slice, including provider-grouped outcomes, validation, provider availability and protected continuation tokens. Evidence: [PR #3 merge](https://github.com/marcosbrandi/MusicHub/commit/51192e3e71f466cdd2a7fc416a1b7a1f87d3510f) and exact-merge-SHA [CI run #51645817177](https://github.com/marcosbrandi/MusicHub/actions/runs/51645817177) succeeded. The integrated slice includes authenticated API handling, consumer-scoped provider access, normalized provider outcomes and protected per-provider continuation tokens.
- [ ] **1.3** Deliver Artist and Track search slices with consistent pagination and provider-level failure isolation.
- [ ] **1.4** Publish and verify OpenAPI, API compatibility and contract/integration tests.

## Phase 2 — Provider registry and application grants

**Goal:** Manage provider definitions, capabilities and consumer-specific grants safely.

- [x] **2.1** Approve and implement the provider capability taxonomy and configuration-backed registry model. Evidence: [`ProviderRegistry`](architecture/provider-registry.md), capability constants and startup configuration validation integrated by [PR #4](https://github.com/marcosbrandi/MusicHub/pull/4); exact-merge-SHA CI [run #51794808712](https://github.com/marcosbrandi/MusicHub/actions/runs/51794808712) succeeded.
- [x] **2.2** Integrate configuration-backed provider definitions and application grants with fail-closed eligibility. Evidence: authenticated `GET /api/v1/providers`, consumer-scoped grants, executable adapter intersection, and regression/API tests in PR #4; exact-merge-SHA CI [run #51794808712](https://github.com/marcosbrandi/MusicHub/actions/runs/51794808712) succeeded.
- [ ] **2.3** Deliver PostgreSQL persistence, migrations, concurrency and lifecycle behavior for the registry, including a partial unique index on `(ConsumerApplicationId, ProviderDefinitionId)` for non-revoked grants so revoked history is retained while a replacement grant can be issued.
- [ ] **2.4** Deliver authorized provider administration, auditing and operational diagnostics without storing provider secrets in registry records.

## Phase 3 — Provider adapters

**Goal:** Execute supported provider searches through safe, deterministic adapters.

- [ ] **3.1** Approve the adapter execution/configuration contract and required SSRF, endpoint, timeout and response-size protections.
- [ ] **3.2** Select the first provider only after official API availability, terms, quotas and access requirements are verified.
- [ ] **3.3** Implement and validate the first live provider adapter and its normalized search/detail behavior.
- [ ] **3.4** Deliver bounded retries, rate limits, caching, partial-failure semantics and provider diagnostics.

## Phase 4 — Reusable consumer integration

**Goal:** Let independent .NET applications consume MusicHub without depending on MusicHub internals.

- [ ] **4.1** Deliver a typed .NET client with versioned public contracts.
- [ ] **4.2** Deliver reusable Blazor/MudBlazor provider-discovery components.
- [ ] **4.3** Deliver consumer configuration and explicit candidate-review/approval workflows while leaving confirmed associations with the consumer.
- [ ] **4.4** Validate client/API compatibility and consumer integration through automated tests.

## Phase 5 — Auth-Gateway integration

**Goal:** Integrate the future generic Other Providers capability without coupling MusicHub to OIDC identity-provider configuration.

- [ ] **5.1** Agree and version the cross-repository Other Providers contract with Auth-Gateway.
- [ ] **5.2** Integrate application-level provider credential access, custody, rotation and revocation through the approved contract.
- [ ] **5.3** Add optional user-delegated provider connections only where required by provider capabilities; validate token lifecycle and isolation.

## Phase 6 — Runtime, security and production operations

**Goal:** Prove local execution, persistence, operational safety and deployment readiness.

- [ ] **6.1** Validate the complete Docker + .NET Aspire topology, API/Web startup and PostgreSQL connectivity locally.
- [ ] **6.2** Validate database migrations, persistence behavior and backup/restore procedures.
- [ ] **6.3** Validate security controls, observability, health checks, quotas and provider failure diagnostics.
- [ ] **6.4** Deliver deployment configuration, CI/CD, rollback and an explicit production-readiness review.

## Current proposals and dependencies

The following PRs remain open Draft proposals and are **not integrated or counted as Completed**:

- [PR #5 — Persistent registry administration design](https://github.com/marcosbrandi/MusicHub/pull/5), branch `design/provider-registry-persistence-admin`, retargeted to `master` and reconciled by normal merge commit `1c99cdf5e65426d796faede580495275e6be0958`. Exact-head CI [run #51795726255](https://github.com/marcosbrandi/MusicHub/actions/runs/51795726255) succeeded on checkpoint head `08fce7540961df0fb83c7c71151ab3bc32485e2d`. The owner-approved logical model remains documentation-only; no schema, migration, persistence implementation, admin endpoint or UI is delivered.
- [PR #6 — PostgreSQL provider registry EF model](https://github.com/marcosbrandi/MusicHub/pull/6), branch `feature/provider-registry-postgres`, head `991d9d798885a2c31d1faf8dbd04c3fb7227d4f1`. It remains Draft and requires re-review against the approved PR #5 model before it can be considered for integration.
- [PR #25 — PostgreSQL migration and audit security specification](https://github.com/marcosbrandi/MusicHub/pull/25), branch `design/postgres-migrations-audit-spec`, head `3601382d15daae406170b7e459eb18f395343a2d`. It remains Draft and documentation-only.

Auth-Gateway and Rockpedia integration remain dependent on independently reviewed contracts and validation in their owning repositories. No external provider has been selected for live integration.

## Current queue

1. Complete the technical review of the owner-approved PR #5 persistence/admin design and validate its exact branch head; keep it Draft until readiness is established.
2. Re-review PR #6 against PR #5's approved composite-FK, identity-binding, grant-lifecycle, audit-privilege and configuration-cutover requirements.
3. Resolve any PR #6 model gaps and validate its exact branch head before considering implementation approval; do not merge it by implication from PR #5 design approval.
4. Review PR #25's migration/audit security specification and keep migrations, roles, triggers and runtime cutover out of scope until separately approved.
5. Validate official provider APIs and terms, then select the first adapter.
6. Coordinate the Auth-Gateway Other Providers contract without changing Auth-Gateway's independent workflow.
7. Build the reusable client/Blazor integration and later the Rockpedia consumer workflow.
8. Validate local Docker/Aspire execution, security and production operations.

## Reconciliation record — 2026-12-23

- Authoritative implementation ref: `master`, exact SHA [`e653c02fb7c4ac5ff5f362b206c60555bc30f051`](https://github.com/marcosbrandi/MusicHub/commit/e653c02fb7c4ac5ff5f362b206c60555bc30f051).
- Exact-SHA CI: [run #51439045966](https://github.com/marcosbrandi/MusicHub/actions/runs/51439045966), conclusion `success`.
- Verified current implementation: solution/project scaffold, initial Blazor shell, AppHost, test-project scaffold and CI workflow. The master branch does not contain the Discovery API endpoints, provider registry implementation, PostgreSQL registry persistence, provider adapters, Auth-Gateway integration or consumer discovery workflows proposed by the open PRs.
- Runtime limitation: no local Docker/Aspire topology, live provider, deployment or production-readiness validation is claimed by this reconciliation.
- Progress calculation: 4 Completed + 0 Partial + 23 Pending = 4 / 27 = 14.8%.
- Open PRs #3–#6 remain proposals and are not counted as integrated progress.

## Related project records

- [Project history](project-history.md).
- [Decision index](decisions/README.md).
- [Foundation](architecture/foundation.md).
- [ADR-0001](decisions/ADR-0001-initial-solution-architecture.md).
- [Project memory](../PROJECT_MEMORY.md).

## Reconciliation record — 2026-12-24 post-merge validation

- Authoritative implementation ref: `master`, exact SHA [`30a314af85cda4ae370dbccaf4b12795f61d085d`](https://github.com/marcosbrandi/MusicHub/commit/30a314af85cda4ae370dbccaf4b12795f61d085d).
- PR #11 (roadmap, progress governance, project history and decision index) was merged into `master` at this SHA. Its required post-merge CI [run #51625036669](https://github.com/marcosbrandi/MusicHub/actions/runs/51625036669) completed successfully against this exact SHA.
- PR #14 (repository-wide batch-query/no-N+1 engineering instructions) was merged at parent commit [`b286039314ed704e22c2fac677d8c4c016bf02e2`](https://github.com/marcosbrandi/MusicHub/commit/b286039314ed704e22c2fac677d8c4c016bf02e2). PR #14 is documentation-only; no runtime N+1 audit or performance optimization is claimed.
- The roadmap's active acceptance criteria remain 4 Completed, 0 Partial and 23 Pending = 14.8%. PRs #3–#6 remain open Draft proposals and do not count as integrated progress.
- The next queue remains review/reconciliation of PRs #3–#6. Initial review comments have been recorded on PRs #3, #4 and #6; none has been merged or promoted out of Draft.
- Validation boundary: the exact-SHA CI proves the repository's configured Restore/Build/Test workflow only. It does not prove local Docker/Aspire execution, live-provider behavior, production authentication, database migrations or production readiness.

## Reconciliation record — 2026-12-24 PR #22 post-merge validation

- PR #22 (roadmap/history/working-memory reconciliation after PRs #11 and #14) was merged into `master` at exact commit [`c905bf82027cb459d59b56591b3959204c745f99`](https://github.com/marcosbrandi/MusicHub/commit/c905bf82027cb459d59b56591b3959204c745f99).
- PR #22 pre-merge CI [run #51626182120](https://github.com/marcosbrandi/MusicHub/actions/runs/51626182120) succeeded on exact head SHA `f8445a28c8366818cd4f48a963da299d5540e1c4`; required post-merge CI [run #51626565902](https://github.com/marcosbrandi/MusicHub/actions/runs/51626565902) succeeded on the exact merge SHA above.
- The active roadmap remains 4 Completed, 0 Partial and 23 Pending = 14.8%. PRs #3–#6 remain open Draft proposals and are not integrated progress.
- PR #3's five initial review findings have been addressed on its branch; see the current PR description and [exact-head CI run #51633205575](https://github.com/marcosbrandi/MusicHub/actions/runs/51633205575). This does not constitute integration or owner approval.
- Validation boundary remains limited to the repository's configured GitHub Actions Restore/Build/Test workflow. No local Docker/Aspire topology, live provider, production authentication, database migration or production readiness is claimed.

## Reconciliation record — 2026-12-24 PR #23 and PR #3 branch review

- PR #23 was merged into `master` at exact commit [`38c23b500945dce9f4508b3d9cc665eada704466`](https://github.com/marcosbrandi/MusicHub/commit/38c23b500945dce9f4508b3d9cc665eada704466). Its post-merge CI [run #51631304921](https://github.com/marcosbrandi/MusicHub/actions/runs/51631304921) succeeded on that exact SHA; automated source-branch cleanup [run #51631432055](https://github.com/marcosbrandi/MusicHub/actions/runs/51631432055) succeeded and the source branch was confirmed absent.
- PR #3 branch reconciliation commit: [`981b893dea9b6a1fbf0ec7d98ec3e5b568a2ed9d`](https://github.com/marcosbrandi/MusicHub/commit/981b893dea9b6a1fbf0ec7d98ec3e5b568a2ed9d), with current master `38c23b500945dce9f4508b3d9cc665eada704466` as first parent. Current PR head at the time of this review: `160d970bef42748c38531d9349e936866bb0d344`; GitHub compare: 40 commits ahead, 0 behind.
- The five initial technical review findings were remediated: continuation-token Data Protection tests; consistent `HasMore`/cursor behavior; upstream timeout cancellation classification; API-boundary tests; and correction of contradictory contract-status text.
- Exact-head CI [run #51633205575](https://github.com/marcosbrandi/MusicHub/actions/runs/51633205575) succeeded on `160d970bef42748c38531d9349e936866bb0d344` (Restore, Build and Test).
- PR #3 remains open and Draft. This review has not authorized changing its Draft status or merging it. The production Auth-Gateway consumer identity contract, provider registry/grant source, live provider API/terms validation, Data Protection key persistence in production, and local Docker/Aspire/production operations remain independent future gates.
- Progress remains 4 Completed, 0 Partial and 23 Pending = 14.8%; no PR #3 work is counted as integrated.


## PR #3 final-review correction — 2026-12-24

- Final review found that a continuation request re-invoked providers that had no continuation token, restarting completed or non-resumable provider streams and potentially duplicating results.
- The Release search handler now queries only providers represented by the supplied continuation-token map when that map is non-empty; an empty map remains an initial search across all eligible providers.
- Added an application test proving that a provider with no continuation token is not invoked again when another provider continues. Implementation/test commit: `5921270b82bf9945a9422bb6b074a8239b7c88d7`.
- Updated the approved pagination explanation to state that providers without a token are not restarted.
- Final exact-head Restore/Build/Test validation is pending. PR #3 remains Draft, unmerged and excluded from progress. The tracking issue and PR description will be synchronized after exact-head validation.


## Reconciliation record — 2026-12-25 branch synchronization and PR #3 integration correction

- Authoritative implementation ref: `master`, exact SHA [`3782b643de0628f1326ef2e9d52c25244577ca42`](https://github.com/marcosbrandi/MusicHub/commit/3782b643de0628f1326ef2e9d52c25244577ca42). This includes the validated Repo-Governance v1.5.0 adoption documentation update.
- PR #3 was already merged into `master` at [`51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`](https://github.com/marcosbrandi/MusicHub/commit/51192e3e71f466cdd2a7fc416a1b7a1f87d3510f); exact-merge-SHA CI [run #51645817177](https://github.com/marcosbrandi/MusicHub/actions/runs/51645817177) succeeded. The earlier proposal-only wording is corrected above.
- PR #4 branch `design/provider-registry-foundation` was synchronized with current `master` using a normal two-parent merge commit [`4b5cb14e22f0409b0ce7908eae29321c113862fe`](https://github.com/marcosbrandi/MusicHub/commit/4b5cb14e22f0409b0ce7908eae29321c113862fe), with the previous PR #4 head as first parent and current master `3782b643de0628f1326ef2e9d52c25244577ca42` as second parent. The v1.5.0 shared-governance adoption record was retained from master. No rebase, force-push or master modification occurred.
- The documentation-reconciled PR #4 head [`e5740ac27346df6645d3dc9f80292fe2083a8b8f`](https://github.com/marcosbrandi/MusicHub/commit/e5740ac27346df6645d3dc9f80292fe2083a8b8f) passed exact-head GitHub Actions CI [run #51719439900](https://github.com/marcosbrandi/MusicHub/actions/runs/51719439900): Restore, Build and Test all succeeded.
- Progress is recalculated as 5 Completed, 1 Partial and 21 Pending = 5.5 / 27 = 20.4%. Criterion 1.1 is Partial because the normalized request/result contracts are integrated, but the capability taxonomy remains in the open PR #4. Criterion 1.2 is Completed based on the integrated Release search slice and exact-SHA CI above.
- PR #4 remains open and Draft; its provider registry implementation is not integrated and is not counted as Completed. No live provider, PostgreSQL persistence, local Docker/Aspire, Auth-Gateway production contract or production readiness is claimed.


## PR #4 integration and post-merge validation — 2026-12-25

- PR #4, [Provider Registry and application grants](https://github.com/marcosbrandi/MusicHub/pull/4), was explicitly authorized by the repository owner, marked ready for review and merged into `master` using a normal merge commit.
- Merge commit: [`fb6bfdb0fa009855cebebf386c322161ebb3f6da`](https://github.com/marcosbrandi/MusicHub/commit/fb6bfdb0fa009855cebebf386c322161ebb3f6da). PR head: `e8381a41c665200ecaab81221ee621573b04298e`.
- Exact-merge-SHA GitHub Actions CI [run #51794808712](https://github.com/marcosbrandi/MusicHub/actions/runs/51794808712) succeeded on the merge commit: Restore, Build and Test all passed.
- The integrated scope includes the configuration-backed provider registry, provider capability taxonomy, application grants, fail-closed effective availability, executable Release adapter mapping, authenticated provider catalog endpoint, startup validation and regression/API tests.
- Criteria 1.1, 2.1 and 2.2 are now Completed. The overall roadmap is 8 Completed, 0 Partial and 19 Pending = 8 / 27 = 29.6%; Phase 1 is 50.0% and Phase 2 is 50.0%.
- PostgreSQL persistence, administrative CRUD/auditing, live provider adapters, production Auth-Gateway integration, local Docker/Aspire validation and production readiness remain pending and are not implied by this integration.
- The cleanup workflow [run #51794921358](https://github.com/marcosbrandi/MusicHub/actions/runs/51794921358) completed successfully after exact-SHA post-merge CI; a subsequent branch search confirmed that `design/provider-registry-foundation` is absent.


## PR #5 approved persistence design — 2026-12-24

- The owner approved the logical ownership boundary between MusicHub's operational provider registry and Auth-Gateway's future credential/connection services, without assuming a shared provider identifier or unpublished Auth-Gateway contract.
- The approved design requires composite foreign keys that prove each granted capability belongs to the provider referenced by its grant; explicit issuer + exact external application identity bindings; database-enforced append-only audit privileges with mutation/audit atomicity; and PostgreSQL as the single runtime source after a controlled, insert-only configuration bootstrap/cutover.
- The design also specifies terminal grant revocation, subsequent-request consistency, restricted audit database roles and a fail-closed rollback strategy. See [Provider Registry persistence and administration design](architecture/provider-registry-persistence-admin.md).
- The PR #5 branch now targets `master`; its former base branch was removed after PR #4's successful post-merge validation and automated cleanup. A normal two-parent reconciliation commit preserves the PR #5 work and the current PR #4/documentation baseline. PR #5 remains Draft and unmerged.
- This is a documentation/design decision only. No PostgreSQL schema, migration, runtime repository, admin endpoint, Auth-Gateway change, live provider or production capability is implemented.
