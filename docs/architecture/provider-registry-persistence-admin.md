# Provider Registry — Persistence and Administration Design

**Status:** Proposed for owner review; no persistence schema, administrative endpoint, authorization integration or UI is implemented by this document.  
**Date:** 2026-12-17  
**Depends on:** Draft PR #3 (Discovery API contract) and Draft PR #4 (configuration-backed Provider Registry).

## 1. Goals and non-goals

This design defines the next evolution of the configuration-backed Provider Registry into a PostgreSQL-backed management capability.

Goals:
- Persist provider definitions, declared capabilities and application-specific grants.
- Preserve the existing Application-facing registry/access boundaries so Discovery does not depend on EF Core or database details.
- Provide a secure administrative workflow and a MudBlazor management UI.
- Record auditable administrative changes and support safe concurrent edits.
- Keep provider credentials, tokens and user-delegated connections outside the registry data model.

Non-goals:
- Implement Auth-Gateway integration or define its unfinished consumer/admin identity contract.
- Store or broker provider secrets, OAuth tokens or user-delegated credentials.
- Allow arbitrary provider URLs, executable adapter code or runtime plugin uploads to be administered from the UI.
- Add live provider adapters or change the public Discovery API contract.
- Introduce a microservice or a separate database service.

## 2. Proposed persistence model

Use PostgreSQL through the existing Infrastructure persistence boundary. The following is a logical model; exact EF Core mappings, key types and migration details belong to an implementation PR.

### ProviderDefinition
- Stable ProviderKey (unique, immutable after creation).
- DisplayName.
- Optional public Website (HTTPS only).
- IsEnabled.
- Created/updated timestamps and actor identifiers.
- Concurrency version.

A provider key is a stable adapter/configuration identity, not an endpoint supplied by an administrator. Do not allow changing it after creation; create a replacement provider definition and migrate grants deliberately if a key must change.

### ProviderCapability
- Provider definition foreign key.
- Capability key, constrained to a capability known to the MusicHub application/runtime.
- Unique (ProviderDefinitionId, CapabilityKey).

The initial known capability vocabulary remains artists.search, releases.search and tracks.search. Adding a capability requires application/runtime support and tests; inserting an arbitrary string through administration must not make an unsupported operation available.

### ApplicationProviderGrant
- Trusted consumer application identifier (ConsumerId), unique together with provider definition.
- Provider definition foreign key.
- Enabled/revoked state.
- Created/updated timestamps and actor identifiers.
- Concurrency version.

### ApplicationProviderGrantCapability
- Grant foreign key.
- Capability key.
- Unique (GrantId, CapabilityKey).

A grant capability must also be declared by its provider and supported by a registered runtime adapter. Effective access is the intersection of provider global enablement, declared capability, enabled application grant, granted capability and runtime adapter availability.

### ConsumerApplication (identity mapping — proposed prerequisite)

A grant must target a stable MusicHub application record, not an arbitrary string copied from a request or an unqualified OIDC `client_id`.

Proposed logical record:
- Internal immutable `ConsumerApplicationId` (opaque stable identifier).
- Display name and lifecycle state.
- Trusted identity binding(s), added only after the Auth-Gateway contract is reviewed. A binding must be scoped by the trusted issuer/authority and the exact application/client identifier, not by a bare client ID alone.
- Created/updated timestamps and concurrency version.

`ApplicationProviderGrant` should reference `ConsumerApplicationId` by foreign key. The API derives the effective consumer application from a validated authenticated principal and a server-side identity-binding lookup. It never accepts the effective consumer ID as authorization evidence from a caller-supplied body, query string or route value.

This is a proposed model, not a claim about the current Auth-Gateway token contract. The exact issuer, audience, claim names, client registration and identity-binding lifecycle remain unresolved until a versioned contract is reviewed. No MusicHub code should guess those values.

### ProviderRegistryAuditEntry
Append-only administrative history:
- Audit entry ID and UTC timestamp.
- Actor subject from the trusted authenticated principal.
- Action (provider.created, provider.updated, provider.enabled, provider.disabled, grant.created, grant.updated, grant.revoked, etc.).
- Target type and stable target identifier.
- Correlation/trace identifier.
- Sanitized before/after snapshots or a structured field-change set.
- Optional reason supplied by the administrator.

Audit records must never include credentials, access tokens, authorization headers, secret values, raw provider responses or other sensitive payloads. The audit write and the state mutation must commit in the same database transaction. Audit entries are not editable/deletable through application APIs.

## 3. Constraints and lifecycle

- Provider keys and capability keys are normalized and validated server-side.
- Provider website, when present, must be HTTPS; it is descriptive metadata and is never used as an arbitrary adapter endpoint.
- Foreign keys and unique constraints enforce provider/capability/grant relationships.
- A grant cannot reference an unknown provider or a capability not declared by that provider.
- Disabling a provider or revoking a grant takes effect immediately for subsequent access evaluations; it does not delete historical records.
- Prefer disable/revoke over hard delete. A provider definition referenced by grants or audit history is retained. Any future archival/purge policy must be explicit and preserve audit requirements.
- Use optimistic concurrency (for example, an application-managed version or PostgreSQL concurrency token) so stale edits return a conflict instead of silently overwriting newer changes.
- Administrative mutation and its audit entry are atomic.
- Read paths should project only metadata/capabilities visible to the authenticated consumer; never expose the entire registry through the public catalog endpoint.

## 4. Authorization boundary

Administrative operations must be protected by a dedicated server-side authorization policy. The eventual policy must consume an administrator permission/role from a trusted, validated authenticated principal or a reviewed server-side authorization decision.

The following are prohibited:
- Trusting a caller-supplied ConsumerId, IsAdmin, role, permission or provider grant.
- Treating possession of an application client identifier as administrative authority.
- Exposing management endpoints while consumer authentication remains the current closed-by-default placeholder.
- Assuming that an OIDC identity-provider allowlist in Auth-Gateway is the MusicHub provider registry or grants MusicHub administration rights.

The exact Auth-Gateway claim/permission contract, token audience, issuer validation, service-to-service model and administrator bootstrap remain a separate cross-project gate. Until that contract is reviewed and implemented, no production administrative write endpoint should be exposed. This document does not modify or advance Auth-Gateway work.

## 5. Proposed application and API boundaries

Keep Application ports independent of persistence:
- Provider registry query/access interfaces for Discovery and consumer-visible catalog.
- Administrative command/query interfaces for provider definitions and application grants.
- An audit writer abstraction used within the same unit of work as administrative mutations.

Infrastructure implements these ports with EF Core/PostgreSQL. API vertical slices handle validation, authorization, mapping and HTTP semantics. Do not leak EF entities or DbContext into Contracts, Client, Blazor or Web.

Candidate administrative routes, subject to later API review:
- GET /api/v1/admin/providers
- POST /api/v1/admin/providers
- GET /api/v1/admin/providers/{providerKey}
- PUT /api/v1/admin/providers/{providerKey}
- POST /api/v1/admin/providers/{providerKey}/enable
- POST /api/v1/admin/providers/{providerKey}/disable
- GET /api/v1/admin/applications/{consumerId}/grants
- PUT /api/v1/admin/applications/{consumerId}/grants
- GET /api/v1/admin/audit

These are route candidates only, not approved public contracts. Apply pagination, filtering, validation problem details, authorization and concurrency semantics consistently. Use ETag/If-Match or an equivalent explicit version contract for updates.

The existing GET /api/v1/providers remains a consumer-scoped view and must not become an administrative listing endpoint.

## 6. MudBlazor administration UI

The future admin UI should provide:
- Provider list with enabled/disabled state and supported capabilities.
- Provider create/edit form with immutable key after creation.
- Application grant editor with provider/capability selection constrained by declared capabilities.
- Clear enable/disable and grant/revoke actions with confirmation.
- Audit history view with actor, timestamp, action, target and sanitized change summary.
- Concurrency conflict handling that asks the administrator to reload/reconcile rather than silently retrying an overwrite.

The UI is not a security boundary. Every API operation must independently enforce authorization and validation. Blazor components call typed Client/API contracts; they do not access Infrastructure or EF Core directly. Keep the implementation JavaScript-free using Blazor and MudBlazor.

## 7. Configuration transition and runtime adapters

The current configuration-backed implementation is the initial source and remains useful for local development/tests. Before enabling PostgreSQL as the authoritative source, define one explicit transition:
- Either use PostgreSQL as the sole runtime source after migration/seeding, retaining configuration only for non-sensitive bootstrap defaults; or
- Support a deliberately specified read-only configuration overlay with deterministic precedence.

Do not silently merge configuration and database grants. Conflicting definitions must not produce ambiguous effective access. Do not allow configuration reload to unexpectedly override administrator changes.

Provider metadata/capabilities do not create runtime adapters. Adapter registration remains code-controlled and capability-specific. A provider is effectively available only when a matching adapter is registered and enabled by policy.

## 8. Security, privacy and operations

- Store no provider secrets or OAuth tokens in these tables, audit records or appsettings committed to the repository.
- Keep application-level provider credentials distinct from optional user-delegated provider connections.
- Use least-privilege database access; the runtime service should not expose direct database access to UI clients.
- Audit administrator mutations, not sensitive secret material or unnecessary personal data.
- Define audit retention, backup and access policy before production.
- Use UTC timestamps and stable actor subject identifiers; avoid logging tokens or full authorization headers.
- Add health/diagnostic signals for registry database availability without exposing consumer grant details.
- Apply migrations through a controlled deployment/startup process; do not let arbitrary web requests run schema migrations.

## 9. Delivery sequence and gates

1. Owner reviews this logical model and authorization boundary.
2. Review the consumer/admin identity contract when Auth-Gateway publishes a versioned contract; do not change Auth-Gateway from this MusicHub work.
3. Approve exact relational schema, capability catalog governance, configuration-to-database transition and migration/seed strategy.
4. Implement Domain/Application abstractions and PostgreSQL Infrastructure with tests.
5. Implement protected administrative API slices only after trusted authorization is available.
6. Implement typed Client contracts and MudBlazor administration UI.
7. Validate migrations, concurrency, audit atomicity, access isolation and CI; later perform Docker/Aspire integration validation.

Until these gates are satisfied, PR #4's configuration-backed foundation remains the only implemented Provider Registry source, with empty defaults and closed-by-default consumer authentication.


## 10. First persistence implementation slice — Draft PR #6

The first EF Core/Npgsql persistence model is being introduced separately from the design proposal.

Implemented in this slice:
- EF Core entity mappings for provider definitions, provider capabilities, consumer applications, application grants, grant capabilities and append-only audit entries.
- PostgreSQL-specific jsonb mapping for sanitized audit change data.
- Unique indexes for provider keys, provider/capability pairs, consumer/provider grants and grant/capability pairs.
- Foreign keys use restrictive delete behavior to preserve grant and audit history.
- Application-managed Version properties are configured as EF Core concurrency tokens.
- A DI extension registers MusicHubDbContext with Npgsql.
- Infrastructure model tests verify table mappings, concurrency metadata and the audit jsonb column type.

Explicitly not implemented in this slice:
- No EF Core migration has been generated or committed, and no database has been created or migrated.
- No database seeding or configuration-to-database cutover is performed.
- No PostgreSQL implementation is wired behind IProviderRegistry or IConsumerProviderAccess.
- No consumer identity binding is added. The existing provisional client_id/NameIdentifier extraction must not be treated as the final Auth-Gateway contract.
- No admin commands/endpoints, audit-writing workflow, UI or runtime adapter registry are introduced.

The last two omissions are intentional. Until a reviewed Auth-Gateway identity-binding contract exists, grants can be represented using an internal ConsumerApplicationId, but the runtime cannot safely resolve the authenticated consumer to that internal ID. The configuration-backed registry therefore remains the active implementation. The next implementation gate is migration generation/validation, followed by a separately reviewed identity-binding and registry source-transition design.
