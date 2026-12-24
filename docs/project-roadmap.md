# MusicHub — Project Roadmap

**Status:** Initial architecture, solution scaffold and GitHub Actions restore/build/test validation are established. Local Docker/Aspire runtime validation and all product capabilities remain pending. Percentages are provisional estimates, not production-readiness claims.

## Progress overview

| Phase | Progress | Scope |
|---|---:|---|
| Foundation and architecture | 100% | Product boundaries, ADR-0001, solution structure, .NET 11 baseline and CI scaffold |
| Domain and discovery contracts | 0% | Normalized provider, search, detail and discovery contracts |
| Provider registry and discovery API | 0% | Provider configuration, capabilities, persistence and consumer API |
| Provider adapters | 0% | First-party provider integrations, normalization and diagnostics |
| Auth-Gateway integration | 0% | Application credentials and optional user-delegated connections |
| Consumer integration | 0% | Reusable .NET client, Blazor components and Rockpedia workflow |
| Runtime and production operations | 10% | CI scaffold exists; local Aspire/Docker, deployment and operational validation remain |

**Estimated overall functional progress: 15%.** The project has a defined foundation and scaffold, but the discovery product itself is not yet implemented.

## Phase 0 — Foundation and architecture

- [x] Establish the independent provider-discovery product scope and ownership boundaries.
- [x] Approve the modular-monolith solution architecture through ADR-0001.
- [x] Establish .NET 11, Clean Architecture, Vertical Slices, Blazor/MudBlazor and PostgreSQL baseline.
- [x] Create the solution scaffold and GitHub Actions restore/build/test workflow.
- [ ] Validate the complete local Docker + Aspire development topology.

## Phase 1 — Domain and discovery contracts

- [ ] Define normalized provider, capability, search, detail and discovery result contracts.
- [ ] Define provider identity, external identifiers and URL semantics.
- [ ] Define candidate-versus-confirmed-association boundaries.
- [ ] Add domain and application tests.

## Phase 2 — Provider registry and Discovery API

- [ ] Implement provider registry and application-level enablement.
- [ ] Implement persistence and provider capability management.
- [ ] Implement deterministic search and detail use cases.
- [ ] Publish OpenAPI contracts and API integration tests.

## Phase 3 — Provider adapters

- [ ] Implement the first provider adapter and its contract tests.
- [ ] Normalize provider responses and diagnostics.
- [ ] Add timeout, retry, rate-limit and error-classification policies.
- [ ] Add further providers through the approved adapter/configuration model.

## Phase 4 — Auth-Gateway integration

- [ ] Define the Other Providers contracts with Auth-Gateway.
- [ ] Integrate application-level provider credentials.
- [ ] Add optional user-delegated connections only where provider capabilities require them.
- [ ] Validate token custody, refresh, rotation and revocation boundaries.

## Phase 5 — Consumer integration

- [ ] Implement reusable .NET client and Blazor/MudBlazor components.
- [ ] Integrate provider discovery into Rockpedia's explicit admin review/import workflow.
- [ ] Keep confirmed provider associations owned by the consuming catalog application.

## Phase 6 — Runtime and production operations

- [ ] Validate local Docker + Aspire execution and PostgreSQL persistence.
- [ ] Validate provider behavior with real external services.
- [ ] Define production hosting, secrets, observability, backup/restore and recovery.
- [ ] Complete security and operational acceptance.

## Evidence and authority

- [Foundation](architecture/foundation.md) — product scope, system boundaries and current decisions.
- [Accepted solution structure](architecture/solution-structure-proposal.md).
- [ADR-0001](decisions/ADR-0001-initial-solution-architecture.md).
- [Project memory](../PROJECT_MEMORY.md) — verified work and current repository context.
- All estimates must be revised only with evidence from merged work and accepted phase criteria.
