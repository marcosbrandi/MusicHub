# MusicHub

MusicHub is an independent, reusable service for integrating music providers and discovering music catalog entries through a consistent API.

Its initial consumer is RockPedia, but MusicHub is designed to support other applications without depending on RockPedia's domain model.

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

## Project documentation

- [Foundation and current decisions](docs/architecture/foundation.md) — project scope, boundaries, provider integration, configuration, security requirements and open decisions.
- [Accepted solution structure](docs/architecture/solution-structure-proposal.md) — project boundaries and repository layout, accepted by ADR-0001.
- [Architecture decision ADR-0001](docs/decisions/ADR-0001-initial-solution-architecture.md) — modular-monolith architecture and project dependency rules.
- [Project memory](PROJECT_MEMORY.md) — repository state, verified work, decisions, branch status and next steps.
- [Agent and contributor instructions](AGENTS.md) — repository workflow and engineering constraints.

## Current status

The foundation and initial solution architecture are documented and accepted. The repository has not yet been scaffolded: no application projects, provider integrations, API runtime or CI workflows are implemented.

API contracts, provider capabilities, the initial provider set and Auth-Gateway integration remain subject to the design and validation gates recorded in the foundation document.

## License

The repository license is to be confirmed before public release.
