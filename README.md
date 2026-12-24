# MusicHub

MusicHub is an independent, reusable service for integrating music providers and discovering music catalog entries through a consistent API. Its initial consumer is Rockpedia, but MusicHub must remain usable by other applications without depending on Rockpedia's domain model.

MusicHub is a discovery and provider-integration service, not a streaming or playback service. It does not host music. Playback remains with external providers.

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

## Scope and ownership

- Integrate external music providers behind normalized contracts.
- Expose deterministic provider search and detail retrieval through a Discovery API.
- Manage provider registry, capabilities and application-level provider availability.
- Support optional user-delegated provider connections through Auth-Gateway when a provider capability requires personal authorization.
- Provide reusable .NET client and Blazor/MudBlazor integration components.
- Keep discovery candidates separate from confirmed consumer-catalog associations.

Rockpedia owns its canonical Artist, Title, Release, Song and track catalog, and initially owns the confirmed associations between its records and external provider recordings. MusicHub returns normalized discovery candidates; consumer applications explicitly select and persist approved matches. MusicHub does not own Rockpedia records, collections or playback.

The initial MusicHub core is AI-independent and must not depend on AI-Gateway. Rockpedia's existing AI agents remain Rockpedia-specific and use AI-Gateway.

## Architecture baseline

- .NET 11 / C# 15
- Clean Architecture + Vertical Slices
- Blazor + MudBlazor
- PostgreSQL
- Docker + .NET Aspire for local development orchestration
- OpenAPI
- No JavaScript unless a genuine Blazor/.NET limitation requires an explicitly justified exception

The accepted solution is a modular monolith. The canonical/default branch is `master`; repository implementation and architecture decisions remain owned by MusicHub.

## Solution structure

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

## Current implementation status

The repository currently contains the initial solution scaffold, development shell, project documentation and GitHub Actions restore/build/test validation. That CI evidence validates the commit and jobs on which it ran; it does not prove that the Docker + Aspire topology has been executed successfully on a local machine.

The following remain implementation and validation work, not delivered capabilities: discovery contracts and use cases, provider registry/persistence, provider adapters, Auth-Gateway integration, consumer-facing discovery workflows, and production hosting. Do not describe the scaffold as production-ready.

## Integration boundaries

### Auth-Gateway

Auth-Gateway is the central platform for application identity and OAuth authorization/token lifecycle. Its future Other Providers capability may also provide application-level credentials and user-delegated connections for non-identity services. MusicHub must not reuse the OIDC identity-provider allowlist as its music-provider registry. See [Auth-Gateway integration boundary](docs/architecture/auth-gateway-integration.md).

### AI-Gateway

AI-Gateway is not a dependency of MusicHub's initial core. Optional MusicHub-specific AI capabilities may be considered in a separately scoped future phase; basic discovery must remain deterministic and functional without AI.

## Project documentation

- [Foundation and current decisions](docs/architecture/foundation.md) — product scope, system boundaries, provider integration and open decisions.
- [Auth-Gateway integration boundary](docs/architecture/auth-gateway-integration.md) — Other Providers responsibility split and security requirements.
- [Accepted solution structure](docs/architecture/solution-structure-proposal.md) — project boundaries and repository layout.
- [Decision index](docs/decisions/README.md) — accepted and proposed project decisions.
- [ADR-0001](docs/decisions/ADR-0001-initial-solution-architecture.md) — modular-monolith architecture and dependency rules.
- [Project history](docs/project-history.md) — significant milestones and verified outcomes.
- [Build and run](docs/development/build-and-run.md) — development setup and validation instructions.
- [Project memory](PROJECT_MEMORY.md) — repository state, decisions and verified work; revalidate live GitHub state.
- [Agent and contributor instructions](AGENTS.md) — repository workflow and engineering constraints.

## License

MusicHub is released under the [MIT License](LICENSE).
