# MusicHub

MusicHub is an independent, reusable service for integrating music providers and discovering music catalog entries through a consistent API.

Its initial consumer is RockPedia, but MusicHub is designed to support other applications without depending on RockPedia's domain model.

## Project progress overview

**Estimated overall progress: 20%.** No production-ready service or live provider integration is claimed.

| Phase | Progress |
|---|---:|
| Product and architecture foundation | 80% |
| Discovery API and normalized contracts | 25% |
| Provider registry and application grants | 25% |
| Provider integration engine and adapters | 5% |
| Reusable consumer integration | 5% |
| Auth-Gateway integration | 5% |
| RockPedia integration | 0% |
| Runtime, security and production readiness | 20% |

Detailed activities, evidence, priorities and acceptance criteria: [Project roadmap](docs/project-roadmap.md).

---

## Scope

- Integrate external music providers behind normalized contracts.
- Expose deterministic provider search and detail retrieval through a Discovery API.
- Manage provider registry, capabilities and application-level provider availability.
- Support optional user-delegated provider connections through Auth-Gateway.
- Provide reusable .NET client and Blazor/MudBlazor integration components.

MusicHub is not a streaming or playback service. It does not host music, and its initial core does not depend on AI or AI-Gateway.

RockPedia remains the system of record for its own catalog and confirmed associations between catalog entries and external provider recordings. Discovery results are candidates; consumer applications explicitly select and persist confirmed associations.

## Architecture baseline

- .NET 11 / C# 15
- Clean Architecture + Vertical Slices
- Blazor and MudBlazor
- PostgreSQL
- Docker + .NET Aspire for development
- OpenAPI
- No JavaScript unless a genuine Blazor/.NET limitation requires an explicitly justified exception

The canonical integration branch is `master`.

## Solution projects

The initial modular-monolith solution is scaffolded under src/ with projects for Domain, Application, Infrastructure, Contracts, API, Client, Blazor, Web and Aspire AppHost. Test projects are under tests/.

## Solution projects

The initial modular-monolith solution is scaffolded under src/ with Domain, Application, Infrastructure, Contracts, API, Client, Blazor, Web and Aspire AppHost projects. Five test projects are under tests/.

## Project documentation

- [Foundation and current decisions](docs/architecture/foundation.md) — project scope, boundaries, provider integration, configuration, security requirements and open decisions.
- [Auth-Gateway integration boundary](docs/architecture/auth-gateway-integration.md) — future Other Providers integration, responsibility split, security invariants and delivery gates.
- [Accepted solution structure](docs/architecture/solution-structure-proposal.md) — project boundaries and repository layout, accepted by ADR-0001.
- [Architecture decision ADR-0001](docs/decisions/ADR-0001-initial-solution-architecture.md) — modular-monolith architecture and project dependency rules.
- [Build and run](docs/development/build-and-run.md)
- [Build and run](docs/development/build-and-run.md)
- [Project memory](PROJECT_MEMORY.md) — repository state, verified work, decisions, branch status and next steps.
- [Agent and contributor instructions](AGENTS.md) — repository workflow and engineering constraints.

## Current status

The initial solution structure and development shell are scaffolded. Discovery contracts, provider configuration, persistence models, Auth-Gateway integration, provider adapters and production hosting remain separate design/implementation tasks. The scaffold has not yet been built or run in a local environment.

API contracts, provider capabilities, the initial provider set and Auth-Gateway integration remain subject to the design and validation gates recorded in the foundation document.

## License

MusicHub is released under the [MIT License](LICENSE).
