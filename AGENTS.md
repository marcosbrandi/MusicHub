# MusicHub repository instructions

## Project authority and boundaries

- `PROJECT_MEMORY.md` is the repository-wide handoff and working memory. Keep it current whenever project scope, architecture, implementation, tests, CI or repository state changes.
- `docs/architecture/foundation.md` is the initial source of truth. Keep confirmed decisions separate from proposals and open questions.
- MusicHub is independent and reusable. Do not introduce RockPedia-specific entity IDs, catalog entities or assumptions into MusicHub contracts.
- RockPedia owns its catalog and, initially, its confirmed associations to external provider recordings.
- MusicHub's initial core is deterministic and AI-independent. Do not add AI-Gateway dependencies or agent workflows to the initial implementation.
- MusicHub is not a streaming, playback or media-hosting service.

## Cross-project consultation

Before changing shared contracts or behavior, consult the current repository memory and the latest relevant memories in:
- `marcosbrandi/Auth-Gateway` for identity, OAuth, application credentials, provider token lifecycle and user-delegated connections.
- `marcosbrandi/Rockpedia` for consumer catalog ownership, discovery workflow and provider-link presentation.

Verify live branch heads and relevant implementation state. If a dependency contract cannot be verified, record the uncertainty instead of assuming its behavior. Update the relevant project documentation and memories when an approved cross-project decision changes.

## Mandatory preflight

1. Confirm the repository, default branch and task-owning branch from live GitHub refs.
2. Read `PROJECT_MEMORY.md`, `README.md` and relevant architecture/decision documents.
3. Inspect current branch head, relevant PRs and CI evidence before making claims about implementation status.
4. Keep proposed, implemented, tested, merged and production-ready states distinct.

## Engineering constraints

- Target .NET 11 / C# 15 and C#.
- Use Clean Architecture for dependency direction and Vertical Slices for feature organization.
- Prefer a modular monolith unless a demonstrated deployment or ownership boundary requires otherwise.
- Use Blazor and MudBlazor for UI.
- Do not use custom JavaScript by default. An exception requires a concrete Blazor/.NET limitation and explicit justification.
- Use PostgreSQL for persistence.
- Use Docker + .NET Aspire for local development workloads.
- Expose and document HTTP contracts with OpenAPI.
- Keep `Program.cs` small and move composition and endpoint mapping into focused modules.
- Avoid a project per feature, generic repositories, mandatory MediatR/message buses and speculative abstractions without a concrete need.
- Keep secrets out of source, consumer configuration, logs and public API responses. Auth-Gateway is the central authority for identity and OAuth/token lifecycle.
- Dynamic provider execution must be designed with SSRF protection, endpoint validation, timeouts, response limits, rate limits, secret isolation and auditability.
- Do not assume provider API availability or equivalent capabilities. Validate official APIs, terms and access requirements before implementing a provider.

## Data access and query efficiency

- Prefer collection-level/batch API contracts and set-based database reads (joins, projections, grouped aggregates and bounded key-set lookups) when loading related collections.
- Audit HTTP/API request fan-out and SQL command fan-out separately across clients, handlers, Application services, repositories, Infrastructure stores and ORM queries.
- Do not perform per-item network or database I/O inside loops, LINQ projections, callbacks or nested handlers when the same data can be loaded in a bounded number of batch operations.
- Do not disguise N+1 by parallelizing per-item calls with `Task.WhenAll`; request and query counts must remain bounded as collection size grows.
- Do not label legitimate single-entity lookups or in-memory processing as N+1 without confirming repeated I/O.
- Preserve deterministic ordering, soft-delete/restore behavior, authorization, tenant/user isolation, publication/visibility rules, merge semantics and domain invariants when batching.
- Add tests or instrumentation proving HTTP request counts and SQL command counts remain bounded as related-row counts grow. Keep the two measurements distinct; use relational/PostgreSQL-backed tests when query translation or execution matters.
- Capture representative baseline and post-fix measurements when runtime measurement is feasible. Static inspection is not runtime performance evidence.
- During integrations, inspect upstream/downstream contracts and inherited code for N+1. Fix repeated I/O in the repository that owns it, not merely at the caller.
- Before closing a feature or integration task, perform and record a focused N+1 scan across the relevant client, API, Application and Infrastructure paths.

## Change and branch rules

- `master` is the default and canonical integration branch.
- Explicitly specify the target branch for every GitHub write; never rely on an implicit default.
- Do not force-push, merge, rebase, cherry-pick, reset, retarget or delete branches/PRs without explicit authorization.
- Do not introduce production migrations, deployment, provider secrets or live external integrations without explicit authorization.
- Update `PROJECT_MEMORY.md` alongside substantive changes, recording branch and commit SHA.
- CI evidence applies only to the exact SHA tested. A green build does not prove runtime, provider, OAuth or production readiness.

## Closeout

1. Re-fetch the relevant branch head after writes.
2. Validate changed files and run available checks.
3. Update project memory and relevant documentation.
4. Report exact branch, SHA, changed files, validation evidence and remaining gates.

## UI standard — shared across the ecosystem (owner, 2026-12-17)

All of the owner's projects follow the same MudBlazor UI pattern:

- MudBlazor is the component library for pages, layouts, navigation, forms, tables, dialogs and dashboard visualizations.
- The home page is a MudBlazor dashboard component — statistics with charts and stat cards, expandable and filterable, with drill-down — not a static landing page.
- The app bar shows the logged-in user icon/menu at the top-right (profile, settings, sign out). Before Auth-Gateway login lands, the Development-only admin-mode toggle occupies that role; afterwards the logged-in role decides what is editable.
- Same pages, routes and endpoints for Admin, regular user and Visitor — the only difference is what is editable or shown; never a separate admin area.
- All code and UI text in English, always and without exception; localization is a future stage.

- Technical reference for evaluating Blazor dashboard/component libraries: https://adminlte.io/blog/blazor-admin-dashboard-templates/ — evaluate and suggest libraries from it when dashboard work comes up. MudBlazor remains the ecosystem standard unless the owner decides otherwise. Candidates worth evaluating: Radzen (charts/data grid), ApexCharts-style charts, and TabBlazor shell/layout ideas. Premium templates are visual reference only; no adoption without an explicit owner decision.
- Visual template reference: https://mudblazorwithjwt.azurewebsites.net/personal/dashboard — dashboard shell (app bar with user avatar/menu top-right, left navigation drawer with sections, breadcrumb, stat cards/charts) and its login component (centered Sign In card) as template references.
