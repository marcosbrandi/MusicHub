# MusicHub solution structure proposal

**Status:** Proposal for owner review — not an approved implementation layout  
**Date:** 2026-12-16  
**Reference:** Current marcosbrandi/Rockpedia master branch, inspected on 2026-12-16

## 1. Design goals

The solution should preserve the project's confirmed baseline:

- .NET 11 / C# 15.
- Clean Architecture for dependency direction.
- Vertical Slices for feature organization.
- Blazor and MudBlazor for the administrative UI and reusable consumer components.
- PostgreSQL for MusicHub-owned operational/configuration data.
- Docker + .NET Aspire for development.
- OpenAPI for the HTTP API.
- A reusable .NET client and reusable Blazor integration package.
- No JavaScript by default.

The project should remain a modular monolith initially. Project boundaries should represent dependency, deployment or package-reuse needs—not individual features.

## 2. Recommended initial solution map

```text
MusicHub/
├── .config/
├── .github/
│   └── workflows/
├── docs/
│   ├── architecture/
│   ├── decisions/
│   └── development/
├── src/
│   ├── MusicHub.Domain/
│   ├── MusicHub.Application/
│   ├── MusicHub.Infrastructure/
│   ├── MusicHub.Contracts/
│   ├── MusicHub.Api/
│   ├── MusicHub.Client/
│   ├── MusicHub.Blazor/
│   ├── MusicHub.Web/
│   └── MusicHub.AppHost/
├── tests/
│   ├── MusicHub.Domain.Tests/
│   ├── MusicHub.Application.Tests/
│   ├── MusicHub.Infrastructure.Tests/
│   ├── MusicHub.Api.Tests/
│   └── MusicHub.Architecture.Tests/
├── Directory.Build.props
├── global.json
├── MusicHub.slnx
├── AGENTS.md
├── PROJECT_MEMORY.md
└── README.md
```

This is a deliberately small first proposal. It does not include a separate provider-adapters project, a separate worker project, or a project per vertical slice.

## 3. Project responsibilities and dependencies

| Project | Responsibility | Expected references |
|---|---|---|
| MusicHub.Domain | MusicHub-owned domain concepts and invariants | None of the outer layers |
| MusicHub.Application | Use cases, vertical slices, validation, ports and provider-discovery orchestration | Domain |
| MusicHub.Infrastructure | PostgreSQL/EF Core persistence, configured provider execution, external adapters and operational implementations | Application, Domain |
| MusicHub.Contracts | Explicit public HTTP request/response contracts and normalized discovery DTOs | No Domain or Infrastructure dependency |
| MusicHub.Api | ASP.NET Core HTTP boundary, OpenAPI, authentication/authorization composition and endpoint mapping | Application, Infrastructure, Contracts |
| MusicHub.Client | Typed .NET client for consumer applications | Contracts |
| MusicHub.Blazor | Reusable Blazor/MudBlazor provider-link components | Contracts; Client only if the final component flow requires it |
| MusicHub.Web | MusicHub administrative web UI for provider registry, configuration, diagnostics and application settings | Client, Blazor where appropriate |
| MusicHub.AppHost | Local Docker + Aspire orchestration | Hosting packages only |

### Dependency principles

- Domain must not depend on EF Core, ASP.NET Core, Blazor, provider SDKs or transport contracts.
- Application defines the ports it needs; Infrastructure implements them.
- API is the composition/transport boundary and must not contain business rules.
- Contracts must not expose Domain entities or EF Core models.
- Client consumes the API over HTTP; it must not reference Infrastructure or Domain.
- Blazor components must not assume a particular consumer catalog entity or ID.
- Admin UI is not a substitute for API authorization. All administrative operations must be protected server-side.

## 4. Provider integration placement

For the initial configuration-driven REST/JSON provider engine:

- Provider execution contracts and ports belong in Application.
- The configuration-driven HTTP executor, response mapping, resilience and persistence implementations belong in Infrastructure.
- Provider definitions are data/configuration, not one hardcoded project per provider.
- Bespoke adapters should initially be registered through a focused Infrastructure extension point.
- A separate MusicHub.Providers.Abstractions project or dynamically loaded provider assemblies should be introduced only if a concrete adapter distribution/versioning requirement justifies the extra boundary.

This avoids making every new provider a compile-time dependency while preserving a path for exceptional provider protocols.

## 5. Public client and component boundary

The proposed split is intentional:

- MusicHub.Contracts provides stable transport DTOs.
- MusicHub.Client provides HTTP communication for .NET consumers.
- MusicHub.Blazor provides reusable presentation components.

The provider-link component must not query a RockPedia-specific SongId. The final component contract remains open because RockPedia initially owns confirmed catalog associations. A consumer may supply already-resolved provider links or use a generic consumer-owned reference contract, subject to an explicit decision.

The component must handle a variable provider set per catalog item. It must not assume that all items have Spotify, Deezer or any fixed provider combination.

## 6. Admin web and hosting

A dedicated MusicHub.Web is proposed for MusicHub's own administrative workflows. The initial administration areas are expected to include provider registry/configuration, application-level provider enablement, provider diagnostics and audit history.

The precise Blazor hosting model (WebAssembly versus another Blazor hosting model), authentication flow and browser/API routing must be settled against the Auth-Gateway contract and shared ecosystem deployment decisions before implementation. RockPedia currently uses Blazor WebAssembly, but that alone does not approve an identical hosting decision for MusicHub.

## 7. Aspire and Docker

The current RockPedia repository uses:

- A .slnx solution.
- Root-level Directory.Build.props.
- A pinned .NET SDK through global.json.
- A local Aspire tool manifest under .config/dotnet-tools.json.
- An AppHost that orchestrates Dockerfile-backed API and Web workloads plus PostgreSQL.
- Repository-root Docker build contexts and multi-stage .NET SDK/runtime images.

These are useful conventions to reuse. MusicHub's AppHost should orchestrate its own API, admin Web and PostgreSQL resources in Docker. It must not copy RockPedia-specific database names, secrets, auth shortcuts or domain resources.

HML/PRD hosting and shared cross-project topology remain outside this proposal.

## 8. Test project rationale

- Domain tests protect domain invariants.
- Application tests validate use cases and orchestration without live providers.
- Infrastructure tests validate EF mappings, persistence and configured provider execution using controlled test doubles or local test services.
- API tests validate HTTP contracts, authorization boundaries and error mapping.
- Architecture tests protect dependency direction and prohibit accidental references between layers.

Client and Blazor component tests can be added when their public contracts and behavior are sufficiently defined; they are not mandatory scaffold projects at the first commit.

## 9. Explicitly deferred

This proposal does not approve or implement:

- Exact API routes, versioning, pagination or discovery DTO fields.
- Provider capability taxonomy or provider configuration schema.
- Specific provider integrations or their credentials.
- Auth-Gateway application-credential/delegated-user integration.
- Provider-link ownership or generic consumer-reference storage.
- Final MusicHub.Blazor component data flow.
- Background refresh, queues, worker processes or distributed infrastructure.
- Dynamically loaded provider assemblies.
- Production hosting, CI/CD deployment or production migrations.
- MusicHub-native AI capabilities.

## 10. Decision gate

The owner should review this structure before the solution is scaffolded. Once approved, record the accepted boundaries in an ADR and update the Foundation document. Any change to the project count should explain the concrete dependency, deployment or package-reuse boundary it protects.
