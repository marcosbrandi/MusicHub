# MusicHub

MusicHub is an independent, reusable service for integrating music providers and discovering music catalog entries through a consistent API. Its initial consumer is Rockpedia, but MusicHub must remain usable by other applications without depending on Rockpedia's domain model.

MusicHub is a discovery and provider-integration service, not a streaming or playback service. It does not host music. Playback remains with external providers.

## Purpose and scope

- Integrate external music providers behind normalized contracts.
- Expose deterministic provider search and detail retrieval through a Discovery API.
- Manage provider registry, capabilities and application-level provider availability.
- Support optional user-delegated provider connections through Auth-Gateway when a provider capability requires personal authorization.
- Provide reusable .NET client and Blazor/MudBlazor integration components.
- Keep discovery candidates separate from confirmed consumer-catalog associations.

Rockpedia owns its canonical Artist, Title, Release, Song and track catalog, and initially owns the confirmed associations between its records and external provider recordings. MusicHub returns normalized discovery candidates; consumer applications explicitly select and persist approved matches. MusicHub does not own Rockpedia records, collections or playback.

## Current capabilities

The repository contains the initial solution scaffold, development shell, AppHost, test-project scaffold, project documentation and GitHub Actions validation. The approved Discovery API contract and first Release search slice were integrated into `master` by [PR #3](https://github.com/marcosbrandi/MusicHub/pull/3), with exact-merge-SHA CI validation. The configuration-backed Provider Registry foundation remains proposed in [Draft PR #4](https://github.com/marcosbrandi/MusicHub/pull/4). The owner-approved logical design for PostgreSQL persistence and administration is proposed in [Draft PR #5](https://github.com/marcosbrandi/MusicHub/pull/5). Draft [PR #6](https://github.com/marcosbrandi/MusicHub/pull/6) maps its grant lifecycle using a partial unique index: Enabled/Disabled grants occupy one current slot, while Revoked grants remain historical and allow a replacement grant. This is EF model metadata only, not a database migration or runtime persistence capability. PRs #4 and #5 are not integrated `master` capabilities. The exact current `master` validation is recorded in the [project roadmap](docs/project-roadmap.md).

The solution uses `.slnx` and contains these application projects under `src/`:

- `MusicHub.Domain`
- `MusicHub.Application`
- `MusicHub.Infrastructure`
- `MusicHub.Contracts`
- `MusicHub.Api`
- `MusicHub.Client`
- `MusicHub.Blazor`
- `MusicHub.Web`
- `MusicHub.AppHost`

The test projects are under `tests/`. See the [accepted solution structure](docs/architecture/solution-structure-proposal.md) and [ADR-0001](docs/decisions/ADR-0001-initial-solution-architecture.md).

The following are not delivered capabilities: complete Discovery API workflows, provider registry/persistence, live provider adapters, Auth-Gateway integration, consumer-facing discovery workflows and production hosting. CI success does not prove local Docker + Aspire execution, live-provider behavior or production readiness.

## Planned direction

- Deliver normalized Artist, Release and Track discovery contracts and deterministic search/detail use cases.
- Add a provider registry, capability model, application-level grants and PostgreSQL-backed administration.
- Implement provider adapters only after official API availability, terms, quotas and access requirements are validated.
- Provide reusable .NET client and Blazor/MudBlazor components for consumer applications.
- Integrate with Auth-Gateway's future generic **Other Providers** capability while keeping application credentials separate from user-delegated provider accounts.
- Keep consumer approval and persistence of confirmed catalog associations in the consuming application.

## Architecture and integrations

### Architecture baseline

- .NET 11 / C# 15
- Clean Architecture + Vertical Slices
- Modular monolith
- Blazor + MudBlazor
- PostgreSQL
- Docker + .NET Aspire for local development orchestration
- OpenAPI
- No JavaScript unless a genuine Blazor/.NET limitation requires an explicitly justified exception

The canonical/default branch is `master`; repository implementation and architecture decisions remain owned by MusicHub.

### Auth-Gateway

Auth-Gateway is the central platform for application identity and OAuth authorization/token lifecycle. Its future Other Providers capability may also provide application-level credentials and user-delegated connections for non-identity services. MusicHub must not reuse the OIDC identity-provider allowlist as its music-provider registry. See [Auth-Gateway integration boundary](docs/architecture/auth-gateway-integration.md).

### AI-Gateway

The initial MusicHub core is AI-independent and must not depend on AI-Gateway. Optional MusicHub-specific AI capabilities may be considered in a separately scoped future phase; basic discovery must remain deterministic and functional without AI. Rockpedia's existing AI agents remain Rockpedia-specific and use AI-Gateway.

## Project progress overview

**Overall progress: 14.8% (4 / 27 active acceptance criteria).** Progress follows the equal-weight Completed (1), Partial (0.5), Pending (0) calculation. Open or Draft pull requests are not counted as integrated progress.

| Phase | Progress |
|---|---:|
| Foundation and architecture | 100.0% |
| Discovery API and normalized contracts | 0.0% |
| Provider registry and application grants | 0.0% |
| Provider adapters | 0.0% |
| Reusable consumer integration | 0.0% |
| Auth-Gateway integration | 0.0% |
| Runtime, security and production operations | 0.0% |

See the [detailed project roadmap](docs/project-roadmap.md) for active acceptance criteria, evidence, priorities and the current queue.

## Getting started

Follow the [build and run guide](docs/development/build-and-run.md) for development setup and validation instructions.

## Documentation map

- [Detailed project roadmap](docs/project-roadmap.md) — active work, acceptance criteria, progress and evidence.
- [Project history](docs/project-history.md) — significant milestones and verified outcomes.
- [Decision index](docs/decisions/README.md) — accepted and proposed project decisions.
- [ADR-0001](docs/decisions/ADR-0001-initial-solution-architecture.md) — modular-monolith architecture and dependency rules.
- [Foundation](docs/architecture/foundation.md) — product scope, system boundaries, provider integration and open decisions.
- [Discovery API proposal](docs/architecture/discovery-api-proposal.md) — owner-approved initial contract and the Release search slice integrated by PR #3.
- [Auth-Gateway integration boundary](docs/architecture/auth-gateway-integration.md) — Other Providers responsibility split and security requirements.
- [Provider Registry proposal](docs/architecture/provider-registry.md) — configuration-backed provider definitions, capabilities and application grants proposed in Draft PR #4.
- [Provider Registry persistence/admin design](docs/architecture/provider-registry-persistence-admin.md) — owner-approved logical persistence model, authorization boundaries, audit guarantees and PostgreSQL cutover strategy proposed in Draft PR #5.
- [PostgreSQL migrations and audit security](docs/architecture/postgres-migrations-audit-security.md) — proposed migration, database-role, append-only audit and PostgreSQL integration-test requirements in Draft PR #25.
- [Accepted solution structure](docs/architecture/solution-structure-proposal.md) — project boundaries and repository layout.
- [Project memory](PROJECT_MEMORY.md) — repository state, decisions and verified work; revalidate live GitHub state.
- [Agent and contributor instructions](AGENTS.md) — repository workflow and engineering constraints.

## License

MusicHub is released under the [MIT License](LICENSE).
