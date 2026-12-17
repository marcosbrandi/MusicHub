# ADR-0001: Initial solution architecture

- **Status:** Accepted
- **Date:** 2026-12-17
- **Decision owners:** MusicHub project owner
- **Supersedes:** The decision gate in `docs/architecture/solution-structure-proposal.md`

## Context

MusicHub needs a maintainable foundation for its deterministic provider integration and discovery capabilities. The initial architecture must support an independent service, a reusable .NET client, reusable Blazor components and an administrative UI without prematurely introducing distributed-system complexity.

The proposed structure was compared with the current RockPedia repository conventions. The reusable conventions are the `.slnx` solution format, root-level build properties, pinned SDK, `src/` and `tests/` organization, documentation folders, and Docker-backed .NET Aspire orchestration. RockPedia-specific domain projects, database details, secrets, authentication shortcuts and runtime assumptions are not to be copied.

## Decision

Adopt a **modular monolith** for the initial implementation, with these projects:

| Project | Responsibility |
|---|---|
| `MusicHub.Domain` | MusicHub-owned domain concepts and invariants |
| `MusicHub.Application` | Use cases, vertical slices, validation, ports and orchestration |
| `MusicHub.Infrastructure` | Persistence, configured provider execution and external integrations |
| `MusicHub.Contracts` | Public HTTP request/response contracts and normalized DTOs |
| `MusicHub.Api` | HTTP boundary, OpenAPI, authentication/authorization composition and endpoint mapping |
| `MusicHub.Client` | Typed .NET client for consumer applications |
| `MusicHub.Blazor` | Reusable Blazor/MudBlazor components |
| `MusicHub.Web` | MusicHub administrative web application |
| `MusicHub.AppHost` | Local Docker + .NET Aspire orchestration |

The solution will use `MusicHub.slnx`, with source projects under `src/`, tests under `tests/`, and documentation under `docs/`.

Initial test projects:

- `MusicHub.Domain.Tests`
- `MusicHub.Application.Tests`
- `MusicHub.Infrastructure.Tests`
- `MusicHub.Api.Tests`
- `MusicHub.Architecture.Tests`

## Dependency rules

- Domain has no dependency on outer layers or infrastructure frameworks.
- Application depends on Domain and defines the ports required by use cases.
- Infrastructure implements Application ports and may depend on Application and Domain.
- Contracts do not expose Domain entities or persistence models.
- API composes Application and Infrastructure and exposes Contracts; business rules do not live in endpoint handlers.
- Client depends on Contracts only.
- Blazor components remain consumer-domain agnostic and must support variable provider sets per item.
- Web uses the API/client boundary; administrative authorization is enforced server-side.
- AppHost is orchestration only.

## Provider integration placement

The initial conventional REST/JSON provider engine belongs in Infrastructure. Provider definitions are configuration/data, not one project per provider. Bespoke providers may use focused adapters registered through an Infrastructure extension point.

A separate provider-abstractions project, dynamically loaded assemblies, a worker process or a separate deployment is not justified yet. Add such a boundary only when a concrete distribution, deployment, security or versioning requirement demonstrates its value.

## Explicitly not decided by this ADR

This decision does not finalize:

- Discovery routes, DTO fields, pagination or API versioning.
- Provider capability taxonomy or provider configuration schema.
- Which external providers will be implemented first.
- Auth-Gateway integration contracts or credential flows.
- Ownership/storage of generic provider-link associations.
- The final Blazor component data flow.
- Cache/refresh policies, quotas, observability details or production hosting.
- A Blazor hosting model for MusicHub.Web.

These remain separate design and validation tasks.

## Consequences

The initial solution has clear dependency and package boundaries while remaining a single deployable application core. The structure avoids a project per feature or provider and keeps consumer-facing packages independent from internal domain and infrastructure types.

Scaffolding may proceed against this decision. External provider access, Auth-Gateway integration and production deployment remain gated by their respective validations.
