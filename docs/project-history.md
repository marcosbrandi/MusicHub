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


## 2026-12-24 — Provider grant replacement lifecycle clarified

- The owner approved correction of a uniqueness contradiction in the PR #5 logical model: terminally revoked grants remain as history, but must not block a later newly approved grant for the same consumer application and provider.
- The design now requires a partial unique index on `(ConsumerApplicationId, ProviderDefinitionId)` for non-revoked grants (`Enabled` or `Disabled`). This permits multiple historical revoked grants while allowing at most one current grant for each pair.
- The same invariant is required in the EF Core model in Draft PR #6. No migration, database schema or runtime grant command is implemented by this design correction.


## 2026-12-24 — Grant replacement uniqueness mapped in Draft PR #6

- Reconciled Draft PR #6 with the approved PR #5 design through normal two-parent merge commit `7845fe44a2d0c2099c976d80aa128aac6b5c1350`, preserving the previous PR #6 head as first parent and updated PR #5 head as second parent.
- The EF Core model now maps a partial unique index on `(ConsumerApplicationId, ProviderDefinitionId)` filtered to `status <> 'Revoked'`; model tests assert this filter. This allows a new grant only after the previous grant has been revoked, while retaining revoked history.
- This is proposed EF model metadata and test coverage only. It does not create a PostgreSQL schema or migration, enforce terminal transitions through a command path, or implement runtime grant operations.


## 2026-12-24 — PostgreSQL migration and audit security specification proposed

- Created documentation-only Draft PR #25, stacked on the reviewed EF Core model proposal PR #6. The specification defines initial schema migration requirements, separate migration/runtime database identities, append-only audit privileges, atomic mutation/audit transactions, terminal grant and identity-binding revocation, and real PostgreSQL integration-test acceptance criteria.
- The specification does not generate/apply migrations, create schema/roles/triggers, implement runtime persistence, expose admin endpoints or authorize database cutover.
- PR #6 exact head remains `991d9d798885a2c31d1faf8dbd04c3fb7227d4f1`; exact-head CI [run #51676967125](https://github.com/marcosbrandi/MusicHub/actions/runs/51676967125) succeeded (Restore, Build and Test). The EF model was not changed by this specification.
- PR #25 is based on PR #6 and remains Draft. No PR was merged into `master`; no Auth-Gateway or AI-Gateway repository was changed.


## 2026-12-24 — PR #25 exact-head CI and model cross-check

- Draft PR #25 validation head `cd6ab52914984f626362959c07e4516f8a483543` passed GitHub Actions [run #51678236806](https://github.com/marcosbrandi/MusicHub/actions/runs/51678236806): Restore, Build and Test succeeded. Subsequent documentation-only synchronization advanced the branch to `96d6dfe2c574678f7de4e727164a71d6f7bd89f8`; no CI run is recorded for that final documentation-only head.
- Cross-check against the PR #6 EF Core model confirmed the seven expected table names, composite grant-capability constraints, active-only identity-binding uniqueness, non-revoked grant partial index, grant status/revocation check, JSONB audit column and concurrency-token properties match the current mapping.
- PR #25 remains a documentation-only Draft proposal. No migrations, schema, roles, triggers, PostgreSQL integration tests, runtime repository, admin API/UI or cutover were implemented. No PR was merged into `master`; integrated progress remains 4/27 (14.8%).
