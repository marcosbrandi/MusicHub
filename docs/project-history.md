# MusicHub — Project History

This file records significant completed milestones and corrections. Routine commits remain in Git history; current status and future work belong in the [project roadmap](project-roadmap.md).

## 2026-12-23 — Shared governance v1.3.0 adopted and validated

- MusicHub adopted Repo-Governance v1.3.0 through [PR #20](https://github.com/marcosbrandi/MusicHub/pull/20).
- Exact governance baseline: `6658389af2e8bab1068c8750d64e3de2bc73277e`.
- Adoption merge commit: [`7cf13e32b21326cb6a4e6ee517c3d6883d767f85`](https://github.com/marcosbrandi/MusicHub/commit/7cf13e32b21326cb6a4e6ee517c3d6883d767f85).
- Post-merge CI run [#51427985482](https://github.com/marcosbrandi/MusicHub/actions/runs/51427985482) succeeded on that exact merge SHA.
- The current `master` reconciliation at [`e653c02fb7c4ac5ff5f362b206c60555bc30f051`](https://github.com/marcosbrandi/MusicHub/commit/e653c02fb7c4ac5ff5f362b206c60555bc30f051) was validated by CI run [#51439045966](https://github.com/marcosbrandi/MusicHub/actions/runs/51439045966).
- This adoption establishes the shared documentation and progress-calculation requirements; it does not imply that future roadmap activities or runtime capabilities have been delivered.


## 2026-12-24 — Roadmap governance and query-efficiency instructions integrated

- [PR #11](https://github.com/marcosbrandi/MusicHub/pull/11) integrated the canonical project roadmap, reproducible progress calculation, README summary, project history and decision index.
- [PR #14](https://github.com/marcosbrandi/MusicHub/pull/14) integrated the repository-wide batch-query/no-N+1 engineering instructions in `AGENTS.md`. It is an instruction change only; no repository-wide N+1 audit or performance measurement is claimed.
- The resulting authoritative `master` commit is [`30a314af85cda4ae370dbccaf4b12795f61d085d`](https://github.com/marcosbrandi/MusicHub/commit/30a314af85cda4ae370dbccaf4b12795f61d085d).
- Post-merge CI [run #51625036669](https://github.com/marcosbrandi/MusicHub/actions/runs/51625036669) completed successfully on that exact SHA.
- The active roadmap remains at 14.8% (4/27). Draft implementation PRs #3–#6 remain proposals; their content is not counted as integrated progress.


## 2026-12-24 — Roadmap reconciliation PR #22 integrated

- [PR #22](https://github.com/marcosbrandi/MusicHub/pull/22) reconciled the project roadmap, history and working memory after PRs #11 and #14.
- Merge commit: [`c905bf82027cb459d59b56591b3959204c745f99`](https://github.com/marcosbrandi/MusicHub/commit/c905bf82027cb459d59b56591b3959204c745f99).
- PR-specific CI [run #51626182120](https://github.com/marcosbrandi/MusicHub/actions/runs/51626182120) passed on the exact PR head; post-merge CI [run #51626565902](https://github.com/marcosbrandi/MusicHub/actions/runs/51626565902) passed on the exact merge commit.
- The active acceptance-criteria baseline remains 4/27 (14.8%). Draft PRs #3–#6 remain unintegrated.
- The next queued review is PR #3; its review findings and independent merge gate remain open.


## 2026-12-24 — Discovery pagination continuation defect corrected on Draft PR #3

- Final readiness review found that continuation requests restarted providers that had no continuation token, which could repeat already completed results and retry failed providers without a resumable cursor.
- The Release search handler now invokes only providers represented by a non-empty continuation-token map; an empty map continues to mean an initial search across all eligible providers.
- Added regression test `ContinuesOnlyProvidersThatHaveContinuationTokens`, updated the approved pagination explanation, project roadmap and project memory.
- Implementation/test commit: `5921270b82bf9945a9422bb6b074a8239b7c88d7`. Documentation reconciliation followed on the same Draft branch.
- PR #3 remains open and Draft. The final consolidated head still requires exact-SHA Restore/Build/Test validation; no merge or progress credit is claimed.


## 2026-12-24 — Provider Registry persistence logical model approved

- The owner approved the logical ownership boundary between MusicHub's operational provider registry and Auth-Gateway's future credential/connection services, without assuming a shared provider identifier or unpublished Auth-Gateway contract.
- The approved design requires composite foreign keys that prove each granted capability belongs to the provider referenced by its grant; explicit issuer + exact external application identity bindings; database-enforced append-only audit privileges with mutation/audit atomicity; and PostgreSQL as the single runtime source after a controlled, insert-only configuration bootstrap/cutover.
- The design also specifies terminal grant revocation, subsequent-request consistency, restricted audit database roles and a fail-closed rollback strategy. See [Provider Registry persistence and administration design](architecture/provider-registry-persistence-admin.md).
- PR #5's source branch was reconciled with the current PR #4 branch by merge commit [`d6659a173d35958c2775a3e16336be1e00a65ce6`](https://github.com/marcosbrandi/MusicHub/commit/d6659a173d35958c2775a3e16336be1e00a65ce6). Its parents preserve both the former PR #5 head and the current PR #4 head. PR #4 and PR #5 remain open Draft; no PR was merged into `master`.
- This is a documentation/design decision only. No PostgreSQL schema, migration, runtime repository, admin endpoint, Auth-Gateway change, live provider or production capability was implemented.


## 2026-12-24 — Discovery API Release search slice integrated

- PR #3 was merged into `master` at exact commit [`51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`](https://github.com/marcosbrandi/MusicHub/commit/51192e3e71f466cdd2a7fc416a1b7a1f87d3510f).
- Required post-merge GitHub Actions CI [run #51645817177](https://github.com/marcosbrandi/MusicHub/actions/runs/51645817177) succeeded on that exact merge SHA.
- This supersedes earlier history entries that described PR #3 as open/Draft. The broader Discovery API phase remains incomplete; Artist and Track search slices and other roadmap criteria remain pending.


## 2026-12-24 — PR #6 branch reconciled and EF model aligned with approved registry design

- Owner authorized normal-merge reconciliation of Draft PR #6 with the current PR #5 base and implementation of the approved relational model corrections.
- Reconciliation commit [`9ec5ea926c5498815aacd32c1914541302217d8f`](https://github.com/marcosbrandi/MusicHub/commit/9ec5ea926c5498815aacd32c1914541302217d8f) preserves former PR #6 head `eb412c28f393d3f3e978ae571498e214b0022ae3` as first parent and PR #5 head `d4b225e6039e8ea6b59c458a560a6f590d921b96` as second parent. It is a two-parent merge; no rebase or force-push.
- EF Core now declares both composite grant-capability foreign keys, the consumer application identity-binding entity with active-only issuer/application uniqueness, the single grant status plus row-state check constraint, and canonical lowercase provider-key check/uniqueness.
- Added model metadata tests for the relationships and constraints. The audit privilege boundary, migrations, runtime write paths, concurrency version increments, actual PostgreSQL integration tests and runtime cutover remain unimplemented.
- PR #6 remains Draft. No PR has been merged into master by this work, and no Auth-Gateway or AI-Gateway changes were made.


## 2026-12-24 — PR #6 EF model CI passed

- The first post-reconciliation run exposed missing central package versions for Microsoft.AspNetCore.Mvc.Testing and YamlDotNet; both were restored while retaining Npgsql.EntityFrameworkCore.PostgreSQL 11.0.0.
- The next run passed Restore and Build but identified two tests querying relational check constraints from EF Core's read-optimized model. Tests were corrected to inspect the EF Core design-time model.
- Final exact-head CI [run #51675315933](https://github.com/marcosbrandi/MusicHub/actions/runs/51675315933) succeeded on [`857605d1a8f42aa5d76c3bb298fc463add573c0d`](https://github.com/marcosbrandi/MusicHub/commit/857605d1a8f42aa5d76c3bb298fc463add573c0d): Restore, Build and Test all passed; Build had zero warnings and zero errors; Infrastructure tests passed 27/27.
- PR #6 remains Draft. The CI result validates the configured .NET build/test workflow and model metadata tests only; no PostgreSQL migration, actual database privilege test, runtime repository, audit workflow, Auth-Gateway integration or production readiness is claimed.


## 2026-12-24 — PR #6 final exact-head validation passed

- GitHub Actions CI [run #51675508825](https://github.com/marcosbrandi/MusicHub/actions/runs/51675508825) succeeded on the exact documentation-synchronized PR #6 head [`f1e558104ee3fc60de386b8f44032895a2b59582`](https://github.com/marcosbrandi/MusicHub/commit/f1e558104ee3fc60de386b8f44032895a2b59582).
- Restore, Build and Test passed; Build had zero warnings and zero errors; Infrastructure tests passed 27/27.
- PR #6 remains Draft and unmerged. No migrations, live PostgreSQL integration, audit privilege enforcement, runtime repository/cutover, administrative API or production readiness is claimed.


## 2026-12-24 — PR #4 technical readiness review and PR #6 exact-head CI

- Completed a technical readiness review of PR #4 at exact head `89ea2cdfc407e5761e7ca385048626f046b2c9bd`. Its branch compares 42 commits ahead and 0 behind current `master` `51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`; exact-head CI [run #51667635688](https://github.com/marcosbrandi/MusicHub/actions/runs/51667635688) succeeded (Restore, Build and Test).
- The review found no blocking defect in the configuration-backed provider registry foundation. Effective availability is intersected with executable adapter support, and configuration validation/API boundary tests are present.
- Recorded the remaining identity gate: `ConsumerIdentity.GetConsumerId` falls back to `NameIdentifier`; this must not be treated as a consumer-application identifier until the versioned Auth-Gateway contract defines the trusted claim/binding. Consumer authentication remains closed by default. PR #4 remains Draft; no promotion or merge was performed.
- PR #6 exact head `55916d557821abfb9c820e2fe02ae05d94da0258` passed exact-head CI [run #51675695104](https://github.com/marcosbrandi/MusicHub/actions/runs/51675695104): Restore, Build and Test. Its branch compares 30 commits ahead and 0 behind PR #5.
- PR #5 and PR #6 remain open Draft. No migrations, PostgreSQL runtime repository, database-role enforcement, audit write path, admin endpoints/UI or production-readiness validation is claimed. Integrated progress remains 4/27 (14.8%).
