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


## 2026-12-25 — PR #4 branch synchronized with current master

- The PR #4 branch `design/provider-registry-foundation` was 3 commits behind `master` after the v1.5.0 adoption documentation updates. It was synchronized using normal merge commit [`4b5cb14e22f0409b0ce7908eae29321c113862fe`](https://github.com/marcosbrandi/MusicHub/commit/4b5cb14e22f0409b0ce7908eae29321c113862fe), preserving the PR branch as first parent and current master `3782b643de0628f1326ef2e9d52c25244577ca42` as second parent. No rebase, force-push or master modification occurred.
- The v1.5.0 shared-governance adoption record from master was preserved. PR #4 remains open and Draft.
- Corrected the stale PR #3 proposal status: PR #3 is integrated at [`51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`](https://github.com/marcosbrandi/MusicHub/commit/51192e3e71f466cdd2a7fc416a1b7a1f87d3510f), with exact-merge-SHA CI [run #51645817177](https://github.com/marcosbrandi/MusicHub/actions/runs/51645817177) successful.
- Roadmap progress is corrected to 5 Completed, 1 Partial and 21 Pending = 20.4%; only the integrated Release search criterion is counted Completed. The remaining capability taxonomy work is identified as Partial and linked to PR #4.


## 2026-12-25 — Provider Registry foundation integrated

- PR #4 ([Provider Registry and application grants](https://github.com/marcosbrandi/MusicHub/pull/4)) was authorized by the repository owner and merged into `master` at [`fb6bfdb0fa009855cebebf386c322161ebb3f6da`](https://github.com/marcosbrandi/MusicHub/commit/fb6bfdb0fa009855cebebf386c322161ebb3f6da).
- Exact-merge-SHA GitHub Actions CI [run #51794808712](https://github.com/marcosbrandi/MusicHub/actions/runs/51794808712) succeeded: Restore, Build and Test.
- Delivered configuration-backed provider definitions, capability taxonomy, per-consumer grants, executable adapter intersection, authenticated provider catalog, startup validation and regression/API tests.
- The source branch cleanup workflow [run #51794921358](https://github.com/marcosbrandi/MusicHub/actions/runs/51794921358) completed successfully after exact-SHA validation; branch search confirmed `design/provider-registry-foundation` is absent.
- Roadmap criteria 1.1, 2.1 and 2.2 are Completed. Overall progress is 8/27 (29.6%).
- PostgreSQL persistence/admin CRUD, live provider adapters, production Auth-Gateway integration, Docker/Aspire validation and production readiness remain outside this delivered scope.


## 2026-12-24 — Provider Registry persistence logical model approved

- The owner approved the logical ownership boundary between MusicHub's operational provider registry and Auth-Gateway's future credential/connection services, without assuming a shared provider identifier or unpublished Auth-Gateway contract.
- The approved design requires composite foreign keys that prove each granted capability belongs to the provider referenced by its grant; explicit issuer + exact external application identity bindings; database-enforced append-only audit privileges with mutation/audit atomicity; and PostgreSQL as the single runtime source after a controlled, insert-only configuration bootstrap/cutover.
- The design also specifies terminal grant revocation, subsequent-request consistency, restricted audit database roles and a fail-closed rollback strategy. See [Provider Registry persistence and administration design](architecture/provider-registry-persistence-admin.md).
- PR #5's source branch was reconciled with the current `master`/PR #4 integration baseline by a normal two-parent merge commit. PR #4 is merged; PR #5 remains open Draft and unmerged.
- This is a documentation/design decision only. No PostgreSQL schema, migration, runtime repository, admin endpoint, Auth-Gateway change, live provider or production capability was implemented.


## 2026-12-24 — Discovery API Release search slice integrated

- PR #3 was merged into `master` at exact commit [`51192e3e71f466cdd2a7fc416a1b7a1f87d3510f`](https://github.com/marcosbrandi/MusicHub/commit/51192e3e71f466cdd2a7fc416a1b7a1f87d3510f).
- Required post-merge GitHub Actions CI [run #51645817177](https://github.com/marcosbrandi/MusicHub/actions/runs/51645817177) succeeded on that exact merge SHA.
- This supersedes earlier history entries that described PR #3 as open/Draft. The broader Discovery API phase remains incomplete; Artist and Track search slices and other roadmap criteria remain pending.


## 2026-12-24 — Provider grant replacement lifecycle clarified

- The owner approved correction of a uniqueness contradiction in the PR #5 logical model: terminally revoked grants remain as history, but must not block a later newly approved grant for the same consumer application and provider.
- The design now requires a partial unique index on `(ConsumerApplicationId, ProviderDefinitionId)` for non-revoked grants (`Enabled` or `Disabled`). This permits multiple historical revoked grants while allowing at most one current grant for each pair.
- The same invariant is required in the EF Core model in Draft PR #6. No migration, database schema or runtime grant command is implemented by this design correction.


## 2026-12-25 — PR #5 branch reconciled with integrated Provider Registry

- After PR #4 merged into `master` at `fb6bfdb0fa009855cebebf386c322161ebb3f6da`, PR #5 was retargeted from the deleted PR #4 source branch to `master`.
- Normal two-parent reconciliation commit: [`1c99cdf5e65426d796faede580495275e6be0958`](https://github.com/marcosbrandi/MusicHub/commit/1c99cdf5e65426d796faede580495275e6be0958), first parent prior PR #5 head `cb835c528810dff8eaa1b7117d4eb59055abf3a2`, second parent documentation reconciliation head `c20074c073c4064e533420a528990fd02fbb1952). No rebase or force-push was used.
- The reconciliation carries the latest README/roadmap/history/project-memory baseline into PR #5 while preserving the owner-approved persistence design.
- Exact-head GitHub Actions CI [run #51795527229](https://github.com/marcosbrandi/MusicHub/actions/runs/51795527229) succeeded on `1c99cdf5e65426d796faede580495275e6be0958`: Restore, Build and Test.
- PR #5 remains Draft and unmerged. No schema, migration, runtime persistence, admin API/UI or Auth-Gateway integration is delivered.


## 2026-12-25 — PR #5 reconciled-head validation

- PR #5's base is now `master`; the former PR #4 base branch was removed only after PR #4's exact-merge-SHA validation and authorized cleanup.
- PR #5 branch reconciliation commit [`1c99cdf5e65426d796faede580495275e6be0958`](https://github.com/marcosbrandi/MusicHub/commit/1c99cdf5e65426d796faede580495275e6be0958) preserves the prior PR #5 head and the documentation reconciliation branch as separate parents.
- The subsequent documentation/identity-binding alignment checkpoint `08fce7540961df0fb83c7c71151ab3bc32485e2d` passed exact-head CI [run #51795726255](https://github.com/marcosbrandi/MusicHub/actions/runs/51795726255): Restore, Build and Test.
- The design now explicitly records active-only uniqueness for external identity bindings, matching the PR #6 EF model's partial index on `RevokedAt IS NULL` while retaining revoked history.
- PR #5 remains Draft and unmerged; no database schema, migration, runtime persistence, admin API/UI or production capability is delivered.

## 2026-12-25 — PR #6 model review

- Draft PR #6 is being reconciled with the current PR #5 design baseline. The proposed EF model includes required creation/update actor identifiers for provider definitions and grants. No migration or runtime persistence is delivered.
