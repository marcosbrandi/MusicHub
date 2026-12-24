# MusicHub — Project Roadmap

**Status:** Active project roadmap; reconciled against the authoritative implementation branch.  
**Last reconciliation:** 2026-12-24  
**Implementation branch:** `master`  
**Implementation SHA:** [`51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`](https://github.com/marcosbrandi/MusicHub/commit/51192e3e71f466cdd2a7fc416a1b7a1f87d3510f)  
**Tracking issue:** [#10 — Project roadmap and progress tracking](https://github.com/marcosbrandi/MusicHub/issues/10)

## Purpose and ownership

MusicHub is an independent, reusable music-provider integration and deterministic discovery service. It is not a streaming or playback service. Rockpedia owns its catalog and confirmed provider associations; MusicHub returns normalized discovery candidates. The initial MusicHub core does not depend on AI-Gateway.

MusicHub owns this roadmap, its priorities, acceptance criteria and delivery decisions. Auth-Gateway and Rockpedia are independent integration partners. Their work is tracked as dependencies and contracts; this roadmap does not claim delivery by another repository.

## Progress calculation

Progress follows the adopted [Repo-Governance v1.3.0 project documentation standard](https://github.com/marcosbrandi/Repo-Governance/blob/6658389af2e8bab1068c8750d64e3de2bc73277e/docs/governance/PROJECT-DOCUMENTATION-STANDARD.md):

- **Completed — 1 point:** integrated into the authoritative implementation branch and passed the criterion's required validation.
- **Partial — 0.5 point:** a measurable part is demonstrated, but the full criterion is not satisfied; evidence and remaining work must be stated.
- **Pending — 0 points:** active work without a demonstrated partial result.
- Parked, deferred, cancelled and exploratory work is excluded from the active denominator.
- Every active criterion has equal weight. Overall progress is calculated directly across all active criteria, not by averaging phase percentages.
- A Draft/open PR is not integrated work. It may count as Partial only when a measurable part of a criterion is demonstrated and its branch/PR evidence is explicit.

**Current result: 4 / 27 = 14.8%.** Four criteria are Completed; no criterion is currently counted as Partial; twenty-three are Pending. Percentages measure completion of these acceptance criteria only, not code quality, production readiness or schedule.

## Progress overview

| Phase | Completed | Partial | Pending | Progress |
|---|---:|---:|---:|---:|
| 0 — Foundation and architecture | 4 | 0 | 0 | 100.0% |
| 1 — Discovery API and normalized contracts | 0 | 0 | 4 | 0.0% |
| 2 — Provider registry and application grants | 0 | 0 | 4 | 0.0% |
| 3 — Provider adapters | 0 | 0 | 4 | 0.0% |
| 4 — Reusable consumer integration | 0 | 0 | 4 | 0.0% |
| 5 — Auth-Gateway integration | 0 | 0 | 3 | 0.0% |
| 6 — Runtime, security and production operations | 0 | 0 | 4 | 0.0% |
| **Overall** | **4** | **0** | **23** | **14.8% (4 / 27)** |

## Phase 0 — Foundation and architecture

**Goal:** Establish the product boundary, accepted architecture, solution scaffold and automated baseline.

- [x] **0.1 Product scope and ownership boundaries documented.** Evidence: [foundation](architecture/foundation.md) on the reconciled `master` SHA.
- [x] **0.2 Modular-monolith architecture accepted.** Evidence: [ADR-0001](decisions/ADR-0001-initial-solution-architecture.md) and the accepted solution structure on the reconciled `master` SHA.
- [x] **0.3 Technology baseline and solution scaffold established.** Evidence: `.NET 11/C# 15`, `global.json`, `MusicHub.slnx`, `src/` and `tests/` projects on the reconciled `master` SHA.
- [x] **0.4 GitHub Actions restore/build/test baseline validated.** Evidence: [CI run #51439045966](https://github.com/marcosbrandi/MusicHub/actions/runs/51439045966), successful for exact `master` SHA [`e653c02fb7c4ac5ff5f362b206c60555bc30f051`](https://github.com/marcosbrandi/MusicHub/commit/e653c02fb7c4ac5ff5f362b206c60555bc30f051).

**Phase result:** 4 / 4 = 100.0%.

## Phase 1 — Discovery API and normalized contracts

**Goal:** Deliver a stable, versioned and deterministic Discovery API with provider-specific outcomes.

- [ ] **1.1** Integrate and validate the approved Artist, Release and Track request/result contracts and capability semantics.
- [ ] **1.2** Integrate the Release search vertical slice, including provider-grouped outcomes, validation, provider availability and protected continuation tokens.
- [ ] **1.3** Deliver Artist and Track search slices with consistent pagination and provider-level failure isolation.
- [ ] **1.4** Publish and verify OpenAPI, API compatibility and contract/integration tests.

## Phase 2 — Provider registry and application grants

**Goal:** Manage provider definitions, capabilities and consumer-specific grants safely.

- [ ] **2.1** Approve and implement the provider capability taxonomy and registry configuration model.
- [ ] **2.2** Integrate configuration-backed provider definitions and application grants with fail-closed eligibility.
- [ ] **2.3** Deliver PostgreSQL persistence, migrations, concurrency and lifecycle behavior for the registry.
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

The following proposals are open Draft work and are **not integrated or counted in the progress calculation**:

- [PR #4 — Provider registry and application grants](https://github.com/marcosbrandi/MusicHub/pull/4), branch `design/provider-registry-foundation`, head `89ea2cdfc407e5761e7ca385048626f046b2c9bd`. Its exact-head GitHub Actions CI [run #126](https://github.com/marcosbrandi/MusicHub/actions/runs/51667635688) succeeded (Restore, Build and Test).
- [PR #5 — Persistent registry administration design](https://github.com/marcosbrandi/MusicHub/pull/5), branch `design/provider-registry-persistence-admin`. Its logical model is owner-approved, but the PR remains Draft and documentation-only; no schema, migration, persistence implementation, admin endpoint or UI is delivered.
- [PR #6 — PostgreSQL provider registry EF model](https://github.com/marcosbrandi/MusicHub/pull/6), branch `feature/provider-registry-postgres`, head `55916d557821abfb9c820e2fe02ae05d94da0258`. Its branch has been reconciled with PR #5 by normal merge commit [`9ec5ea926c5498815aacd32c1914541302217d8f`](https://github.com/marcosbrandi/MusicHub/commit/9ec5ea926c5498815aacd32c1914541302217d8f) and compares 30 commits ahead, 0 behind PR #5. The EF model declares composite grant-capability foreign keys, consumer identity bindings, a single grant lifecycle status and canonical lowercase provider-key constraints, with model-level tests. Exact-head CI [run #51675695104](https://github.com/marcosbrandi/MusicHub/actions/runs/51675695104) succeeded on this exact head (Restore, Build and Test). PR #6 remains Draft. No migrations or PostgreSQL runtime implementation are delivered.

[PR #3 — Discovery contract and Release search](https://github.com/marcosbrandi/MusicHub/pull/3) was merged into `master` at `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`; exact-merge-SHA post-merge CI [run #109](https://github.com/marcosbrandi/MusicHub/actions/runs/51645817177) succeeded. Its integrated work is reflected in the implementation branch, but the broader Discovery API phase remains pending.

Auth-Gateway and Rockpedia integration remain dependent on independently reviewed contracts and validation in their owning repositories. No external provider has been selected for live integration.

## Current queue

1. The technical readiness review of PR #4 is complete; the current configuration-backed registry path has no blocking finding. Obtain the owner's separate readiness/integration decision and keep PR #4 Draft until then. Do not enable consumer authentication until the versioned Auth-Gateway contract explicitly defines trusted consumer-application identity.
2. Keep PR #5 Draft. Its logical model is owner-approved; verify its documentation against the reconciled PR #4 base and refresh its validation evidence before any integration decision.
3. Review the reconciled PR #6 EF model on exact head `55916d557821abfb9c820e2fe02ae05d94da0258`; exact-head CI run #51675695104 passed. Keep PR #6 Draft until a separate implementation-readiness decision.
4. Keep migrations, restricted PostgreSQL audit roles, mutation/audit atomicity integration tests, runtime cutover and concurrency write-path behavior as explicit subsequent gates; do not infer these from model metadata tests.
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


## Reconciliation record — 2026-12-24 provider registry design review

- Authoritative implementation ref: `master`, exact SHA [`51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`](https://github.com/marcosbrandi/MusicHub/commit/51192e3e71f466cdd2a7fc416a1b7a1f87d3510f).
- PR #3 is integrated at this exact merge commit; required post-merge CI [run #51645817177](https://github.com/marcosbrandi/MusicHub/actions/runs/51645817177) succeeded on the exact SHA.
- PR #4 current head `89ea2cdfc407e5761e7ca385048626f046b2c9bd` passed exact-head CI [run #51667635688](https://github.com/marcosbrandi/MusicHub/actions/runs/51667635688). PR #4 remains Draft and unmerged.
- PR #5's stacked branch was reconciled by merge commit [`d6659a173d35958c2775a3e16336be1e00a65ce6`](https://github.com/marcosbrandi/MusicHub/commit/d6659a173d35958c2775a3e16336be1e00a65ce6), with prior PR #5 head `baff3505aef11a5a1d1dd92e598cf74ba49eed19` as first parent and current PR #4 head `89ea2cdfc407e5761e7ca385048626f046b2c9bd` as second parent. PR #5 remains Draft; this did not merge PR #4 or change `master`.
- The owner approved the PR #5 logical ownership boundary, composite grant-capability foreign keys, explicit issuer/application identity bindings, database-enforced append-only audit, and PostgreSQL as the sole runtime authority after controlled cutover. See [persistence/admin design](architecture/provider-registry-persistence-admin.md).
- The progress baseline remains 4 Completed, 0 Partial and 23 Pending = 14.8%. Design approval and open Draft PRs do not count as integrated implementation.
- No PR #5 CI success, PostgreSQL migration, runtime persistence, Auth-Gateway integration, local Docker/Aspire execution or production readiness is claimed by this design review.


## Reconciliation record — 2026-12-24 PR #6 branch/model update

- PR #6 branch `feature/provider-registry-postgres` was reconciled with the current PR #5 head `d4b225e6039e8ea6b59c458a560a6f590d921b96` by normal two-parent merge commit [`9ec5ea926c5498815aacd32c1914541302217d8f`](https://github.com/marcosbrandi/MusicHub/commit/9ec5ea926c5498815aacd32c1914541302217d8f). Its first parent is the former PR #6 head `eb412c28f393d3f3e978ae571498e214b0022ae3`; its second parent is PR #5's reconciled head. No rebase or force-push was used.
- The EF model now maps composite foreign keys from grant capabilities to both their grant/provider pair and provider/capability pair; explicit consumer identity bindings with an active-only unique issuer/application index; a single Enabled/Disabled/Revoked grant status with a row-state check constraint; and canonical lowercase provider keys with a database check plus unique key.
- Model-level tests were added for these relationships and constraints. This is not a migration or a PostgreSQL integration test.
- Audit append-only enforcement remains a migration/deployment gate: separate migration-owner and runtime roles, no runtime UPDATE/DELETE/TRUNCATE or table/schema ownership, and actual privilege plus mutation/audit atomicity tests are still required.
- Grant terminal-revocation transition enforcement and application-managed concurrency version increments are not implemented by this model-only PR.
- PR #6 remains Draft. No runtime registry cutover, admin endpoint, Auth-Gateway contract, production database or production readiness is claimed. Integrated roadmap progress remains 4/27 (14.8%).


## Reconciliation record — 2026-12-24 PR #6 CI validation

- Exact model-validation head: [`857605d1a8f42aa5d76c3bb298fc463add573c0d`](https://github.com/marcosbrandi/MusicHub/commit/857605d1a8f42aa5d76c3bb298fc463add573c0d).
- GitHub Actions CI [run #51675315933](https://github.com/marcosbrandi/MusicHub/actions/runs/51675315933) completed successfully on that exact head: Restore, Build and Test; Build reported zero warnings and zero errors.
- The corrected Infrastructure model tests passed (27 total in that project). The earlier run #51675100566 exposed a package-version omission caused by the stacked-branch tree resolution; central package versions were restored. Run #51675282692 then passed on the test-fix head, and run #51675315933 passed on the subsequent CI-workflow head.
- The test suite now inspects relational check constraints through EF Core's design-time model rather than its read-optimized runtime model.
- PR #6 remains Draft and 21 commits ahead / 0 behind PR #5 at the time of this reconciliation. No migration, PostgreSQL database integration, audit role enforcement, write path, concurrency version increment, runtime cutover or admin endpoint is implemented.
- Progress remains 4/27 (14.8%); no Draft PR is counted as integrated.


## Reconciliation record — 2026-12-24 final PR #6 exact-head validation

- Final documentation-synchronized PR #6 source head at validation: [`f1e558104ee3fc60de386b8f44032895a2b59582`](https://github.com/marcosbrandi/MusicHub/commit/f1e558104ee3fc60de386b8f44032895a2b59582).
- GitHub Actions CI [run #51675508825](https://github.com/marcosbrandi/MusicHub/actions/runs/51675508825) succeeded on that exact head. Restore, Build and Test passed; Build reported zero warnings and zero errors.
- The model/test correction is validated, but this is still an EF Core metadata/model proposal only. No migration, live PostgreSQL constraint test, restricted audit-role test, runtime write path, concurrency update behavior, registry repository/cutover, admin endpoint or production readiness is claimed.
- PR #6 remains Draft, 27 commits ahead and 0 behind PR #5. PR #4 and PR #5 remain Draft. Integrated progress remains 4/27 (14.8%).


## Reconciliation record — 2026-12-24 PR #4 technical review and PR #6 exact-head validation

- PR #4 technical readiness review was completed against head `89ea2cdfc407e5761e7ca385048626f046b2c9bd`, based on current `master` `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`; the branch compares 42 commits ahead and 0 behind. Exact-head CI [run #51667635688](https://github.com/marcosbrandi/MusicHub/actions/runs/51667635688) succeeded (Restore, Build and Test).
- Review confirmed that effective provider availability intersects global enablement, declared capabilities, consumer grants and executable Release-search adapter support; configuration validation and API identity-boundary tests are present. No blocking defect was identified in the current configuration-backed foundation.
- Identity gate: `ConsumerIdentity.GetConsumerId` currently falls back from `client_id` to `NameIdentifier`. The API authentication handler remains closed by default. Do not wire production Auth-Gateway authentication or treat `NameIdentifier` as a consumer-application identifier until the versioned cross-repository contract explicitly defines the trusted application identity claim/binding.
- PR #4 remains open Draft. The review does not promote or merge it.
- PR #6 current exact head is `55916d557821abfb9c820e2fe02ae05d94da0258`, 30 commits ahead and 0 behind PR #5. Exact-head CI [run #51675695104](https://github.com/marcosbrandi/MusicHub/actions/runs/51675695104) succeeded on that SHA (Restore, Build and Test).
- PRs #5 and #6 remain open Draft. The owner-approved PR #5 logical model and the PR #6 EF metadata model remain proposals until integrated. No migrations, PostgreSQL runtime repository, database-role enforcement, audit write path, admin API/UI, local Docker/Aspire validation or production readiness is claimed.
- Integrated roadmap progress remains 4/27 (14.8%). No changes to `master`, Auth-Gateway or AI-Gateway were made.
