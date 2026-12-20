# MusicHub — Project Roadmap

**Baseline date:** 2026-12-19  
**Canonical branch:** `master`  
**Tracking issue:** [#10](https://github.com/marcosbrandi/MusicHub/issues/10)  
**Status:** Initial roadmap; early-stage estimates based on foundation documents and open PRs.

## Project autonomy and README synchronization

This project owns its scope, architecture, priorities, roadmap, acceptance criteria and releases independently. Other projects are integration partners, not governance authorities. Record cross-project dependencies as versioned contracts, risks and integration status; each owner validates its own deliverables with repository evidence. Contract changes require coordination, not unilateral changes to another project's priorities.

After each completed activity, update this roadmap and its tracking issue. Keep the master README's compact phase/percentage table and roadmap link synchronized with this document; do not duplicate task details there. Update the README through a PR, respecting branch protection. Percentages remain estimates, not production-readiness claims.

## Purpose and measurement rules

MusicHub is an independent music-provider integration and deterministic discovery service. It is not a streaming/playback service and its initial core does not depend on AI-Gateway. RockPedia owns its own catalog and confirmed associations; MusicHub returns candidates and normalized provider metadata.

- This roadmap covers MusicHub's own service, API, provider registry, client libraries and operational readiness.
- RockPedia owns catalog records and confirmed provider links; Auth-Gateway owns shared identity and the future generic Other Providers credential platform.
- A discovery result is only a candidate until the consumer explicitly approves and persists the association.
- Open/Draft PRs are in progress, not completed.
- Update this roadmap and its tracking issue after every completed activity, recording exact branch, SHA, CI, validation and cross-project impact.
- Percentages are provisional estimates and must be recalibrated as acceptance criteria are audited.

## Executive baseline

| Workstream | Estimate | State |
|---|---:|---|
| Product scope and architecture foundation | 80% | Foundation and scaffold exist; some contracts remain open |
| Discovery API and normalized contracts | 25% | Proposal and initial Release-search slice are in Draft PR |
| Provider registry and application grants | 25% | Initial implementation and persistence are in Draft PRs |
| Provider adapters and discovery execution | 5% | No live provider adapter confirmed |
| Client SDK and Blazor components | 5% | Planned |
| Auth-Gateway Other Providers integration | 5% | Boundary documented; shared contract not designed |
| RockPedia consumer integration | 0% | Not implemented |
| Runtime, security and production operations | 20% | CI scaffold exists; local Docker/Aspire validation pending |

**Provisional overall progress: 20%.** No production-ready service or live provider integration is claimed.

## Phases and activities

### Phase 0 — Product and architecture foundation
**Estimate: 80% — foundation established, some decisions open**

- [x] Independent service boundary; RockPedia is a consumer, not a dependency.
- [x] .NET 11, Clean Architecture, Vertical Slices, PostgreSQL, Blazor/MudBlazor, Docker/Aspire.
- [x] Modular-monolith solution scaffold and test projects.
- [x] OpenAPI and deterministic discovery direction.
- [ ] Finalize provider capability taxonomy and configuration schema.
- [ ] Approve Discovery API route/DTO/pagination/versioning contract.
- [ ] Finalize Blazor component contract and data flow.

### Phase 1 — Discovery API and normalized contracts
**Estimate: 25% — initial work in Draft PR**

- [ ] Approve versioned Artist/Title/Track search and detail routes.
- [ ] Define provider-grouped results, partial failures and provider-specific opaque continuation tokens.
- [ ] Define entity-specific normalized DTOs and optional metadata semantics.
- [ ] Implement Release search slice and expand to Artist/Title/Track.
- [ ] Add contract tests, pagination and API compatibility tests.
- [ ] Document discovery candidates vs confirmed consumer associations.

### Phase 2 — Provider registry and application grants
**Estimate: 25% — initial implementation in Draft PRs**

- [ ] Finalize provider registry, capabilities and enablement model.
- [ ] Persist providers and consumer application grants in PostgreSQL.
- [ ] Implement administration and connection/test workflows.
- [ ] Define per-application provider availability and authorization.
- [ ] Add auditing, diagnostics and safe secret references.
- [ ] Validate concurrency, migration and lifecycle behavior.

### Phase 3 — Provider integration engine and adapters
**Estimate: 5% — not started beyond design**

- [ ] Define configuration-driven REST/JSON adapter capabilities.
- [ ] Add SSRF, HTTPS, endpoint allowlist, timeout, response-size and secret-isolation protections.
- [ ] Select initial providers only after official API/terms validation.
- [ ] Implement first provider adapter and deterministic search/detail retrieval.
- [ ] Add retries, quotas, caching, partial failure and health diagnostics.
- [ ] Add custom adapters only where provider behavior cannot be represented safely by configuration.

### Phase 4 — Reusable consumer integration
**Estimate: 5% — planned**

- [ ] Implement typed .NET client.
- [ ] Implement reusable Blazor/MudBlazor components.
- [ ] Define consumer configuration and provider capability discovery.
- [ ] Add integration tests against the API and client.
- [ ] Version and document public contracts.

### Phase 5 — Auth-Gateway integration
**Estimate: 5% — boundary documented only**

- [x] Document responsibility split and future Other Providers boundary.
- [ ] Design shared provider category/adapter and credential contracts with Auth-Gateway.
- [ ] Support application-level provider credentials separately from user-delegated account connections.
- [ ] Implement secure credential retrieval, rotation, refresh and revocation according to the approved contract.
- [ ] Preserve separation from consumer application login and upstream OIDC identity federation.
- [ ] Add cross-repository contract tests and operational diagnostics.

### Phase 6 — RockPedia integration
**Estimate: 0% — not started**

- [ ] Integrate MusicHub Discovery API into RockPedia admin search workflow.
- [ ] Search Artists, Titles/Releases and track entries.
- [ ] Show provider-specific candidate results and provenance.
- [ ] Let an administrator approve a candidate; persist confirmed associations in RockPedia.
- [ ] Display provider icons/links to regular users where an association exists.
- [ ] Verify MusicHub remains independent of RockPedia domain entities.

### Phase 7 — Runtime, security and production readiness
**Estimate: 20% — scaffold only**

- [x] GitHub Actions restore/build/test baseline.
- [ ] Local Docker + Aspire topology validation and API/Web smoke tests.
- [ ] PostgreSQL migrations, backup/restore and persistence validation.
- [ ] Observability, health checks, rate limits and provider diagnostics.
- [ ] Security review, SSRF tests and secret handling verification.
- [ ] Deployment, environment configuration, CI/CD and rollback.
- [ ] Production readiness review and owner authorization.

## Current queue

| Order | Activity | Priority | Status |
|---:|---|---|---|
| 1 | Review and reconcile open Discovery API PR #3 and provider registry PRs #4–#6 | Critical | Open Draft PRs |
| 2 | Approve Discovery contracts and provider capability taxonomy | High | Partially designed |
| 3 | Complete registry persistence/admin lifecycle | High | In progress in Draft PRs |
| 4 | Select and implement first provider after API/terms validation | High | Not started |
| 5 | Design Auth-Gateway Other Providers contracts jointly | High | Boundary only |
| 6 | Build client/Blazor integration and connect RockPedia | Later | Not started |
| 7 | Local Docker/Aspire and production operations | Later | Pending |

## Open PRs at baseline

- PR #3 — Discovery contract and Release search: open Draft; not integrated.
- PR #4 — Provider registry and application grants: open Draft; not integrated.
- PR #5 — Persistent provider registry administration design: open Draft; not integrated.
- PR #6 — PostgreSQL provider registry EF model: open Draft; not integrated.

Revalidate live PR heads and CI before treating any activity as complete.

## Change history

- **2026-12-19:** Initial roadmap and progress baseline created. Percentages are provisional.
