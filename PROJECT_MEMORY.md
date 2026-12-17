# MusicHub — Project Memory

**Canonical repository:** https://github.com/marcosbrandi/MusicHub  
**Default/canonical branch:** `master`  
**Status:** Repository foundation; no application implementation yet  
**Last reconciled:** 2026-12-16

## 1. Repository state

- Repository: private GitHub repository `marcosbrandi/MusicHub`.
- Default branch: `master` (verified through GitHub repository metadata).
- Branches observed: `master` and `main`.
- `master` contains the initial documentation foundation; `main` remains at the original initialization commit.
- `main` head: `2a3d3996c1c1b9dc8e78b6c48c992cac46c0fb88`.
- `master` head immediately before this memory reconciliation: `1ed15d9053e252ee07c328a1fe3deb37bf9edb5f`.
- The initial README was created in commit `2a3d3996c1c1b9dc8e78b6c48c992cac46c0fb88`.
- The repository foundation added `AGENTS.md`, `PROJECT_MEMORY.md`, `docs/architecture/foundation.md`, `docs/architecture/solution-structure-proposal.md` and an expanded `README.md`.
- No solution, projects, tests, provider adapters or runtime workflows are implemented yet.

The branch map and commit SHAs must be refreshed after every repository write. Do not treat this snapshot as current after subsequent commits.

## 2. Product and architecture authority

The consolidated baseline is [Foundation](docs/architecture/foundation.md). Confirmed boundaries include:

- MusicHub is an independent, reusable provider integration and discovery service.
- RockPedia is the initial consumer, not a dependency or domain authority for MusicHub.
- RockPedia owns its catalog and initially owns confirmed links/associations to external provider recordings.
- MusicHub exposes deterministic provider discovery and normalized provider metadata.
- MusicHub is not a streaming/playback service.
- The initial core is AI-independent and must not depend on AI-Gateway.
- Auth-Gateway is the central authority for application identity, OAuth authorization and token lifecycle.
- Application-level provider enablement is separate from user-delegated provider account connections.
- Provider links vary per catalog item; consumer UI must not assume every item has the same providers.
- Discovery candidates are not confirmed associations. Consumer applications explicitly select and persist approved matches.

## 3. Technology baseline

- .NET 11 / C# 15
- Clean Architecture + Vertical Slices
- Blazor + MudBlazor
- PostgreSQL
- Docker + .NET Aspire for development
- OpenAPI
- No JavaScript unless a genuine Blazor/.NET limitation requires an explicitly justified exception

The precise solution/project layout remains a proposal in [Solution structure proposal](docs/architecture/solution-structure-proposal.md). It was informed by the current RockPedia repository, which uses a `.slnx` solution, `src/` and `tests/`, and documentation grouped under `docs/architecture`, `docs/decisions` and `docs/development`. RockPedia also uses root-level `Directory.Build.props`, a pinned SDK, Aspire tool manifest, Dockerfile-backed API/Web workloads and PostgreSQL in its AppHost. These are reference conventions, not a requirement to copy RockPedia-specific projects or runtime behavior.

## 4. Cross-project dependencies

- **Auth-Gateway:** identity, application-level provider credentials, OAuth and user-delegated token lifecycle. Consult its live `PROJECT_MEMORY.md` before changing shared contracts.
- **RockPedia:** first consumer; owns catalog records and confirmed provider associations. Consult its live `PROJECT_MEMORY.md` before changing consumer integration contracts.
- **AI-Gateway:** no initial MusicHub core dependency. Future AI capability, if ever approved, must be optional and separately scoped.

## 5. Implementation status

| Area | Status |
|---|---|
| Repository created | Complete |
| `master` set as default branch | Verified |
| Foundation document | Added at `docs/architecture/foundation.md`; duplicate decision numbering corrected |
| Solution structure | Documented as proposal; awaiting owner approval |
| README | Expanded with scope, architecture baseline and documentation links |
| Repository instructions | Initial `AGENTS.md` added |
| Persistent project memory | Initialized and reconciled |
| Solution and projects | Not started |
| API contracts/routes | Open design |
| Provider capability taxonomy | Open design |
| Provider configuration schema | Open design |
| Initial provider selection | Requires official API/terms validation |
| Auth-Gateway integration contract | Requires cross-project verification |
| CI/build/test workflows | Not started |
| Docker/Aspire scaffold | Not started |

## 6. Open decisions and gates

Use section 15 of [Foundation](docs/architecture/foundation.md) as the authoritative open-decision list. In particular, do not silently decide:

- Whether to approve or revise the proposed solution/project layout and API hosting shape.
- Discovery API routes, contracts, pagination and versioning.
- Provider capability taxonomy and configuration schema.
- Initial provider set and the supported capabilities of each provider.
- Auth-Gateway credential and delegated-authorization integration details.
- Ownership/storage of generic provider-link associations versus consumer-owned associations.
- Final `MusicHub.Blazor` component contract and data flow.
- Caching, quotas, refresh policies, audit and observability.
- Custom adapter loading/extension strategy.
- Priority of future MusicHub-native AI.

## 7. Next steps

1. Review and approve/revise the solution structure proposal.
2. Resolve the minimum API, provider-execution and persistence boundaries needed for the initial scaffold.
3. Verify Auth-Gateway integration contracts and provider API feasibility before implementing real provider access.
4. Record accepted structure in an ADR and update Foundation.
5. Create the solution scaffold and CI validation only after the project boundaries are agreed.

## 8. Update protocol

For every substantive change:
- Update this file on the branch where the work occurs.
- Record exact branch and commit SHA.
- Distinguish proposed, implemented, tested, merged and production-ready work.
- Record relevant CI evidence against the exact SHA.
- Preserve open decisions and cross-project impacts.
- Reconcile branch status rather than overwriting still-relevant work from another branch.
