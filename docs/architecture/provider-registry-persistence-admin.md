# Provider Registry — Persistence and Administration Design

**Status:** Owner-approved logical model; EF Core model implementation is proposed in Draft PR #6. No migration, database schema, administrative endpoint, authorization integration or UI is implemented.  
**Date:** 2026-12-24  
**Depends on:** PR #3 is merged into `master`; Draft PR #4 provides the configuration-backed Provider Registry foundation.

## 1. Goals and non-goals

This design defines the next evolution of the configuration-backed Provider Registry into a PostgreSQL-backed management capability.

Goals:
- Persist provider definitions, declared capabilities, trusted consumer applications and application-specific grants.
- Preserve the existing Application-facing registry/access boundaries so Discovery does not depend on EF Core or database details.
- Provide a secure administrative workflow and a MudBlazor management UI.
- Record append-only administrative changes and support safe concurrent edits.
- Keep provider credentials, tokens and user-delegated connections outside the registry data model.
- Define one authoritative runtime source and an explicit configuration-to-database cutover.

Non-goals:
- Implement Auth-Gateway integration or define its unfinished consumer/admin identity contract.
- Store or broker provider secrets, OAuth tokens or user-delegated credentials in MusicHub.
- Allow arbitrary provider URLs, executable adapter code or runtime plugin uploads to be administered from the UI.
- Add live provider adapters or change the public Discovery API contract.
- Introduce a microservice or a separate database service.
- Approve the implementation PR, migrations, production endpoints or production deployment.

## 2. Ownership boundaries

### MusicHub owns its operational registry

MusicHub is authoritative for the provider definitions and metadata required by MusicHub itself:
- Stable MusicHub `ProviderKey` and display metadata.
- MusicHub-supported capability declarations.
- Global provider enablement.
- Code-registered executable adapter availability.
- Consumer-application grants and the effective availability decision.
- MusicHub registry administration and its audit history.

The MusicHub `ProviderKey` is a local adapter/integration identity. It is not an Auth-Gateway identifier, and this design does not assume that both systems share a canonical provider ID or metadata record.

### Auth-Gateway owns credential and connection services

The expected future Auth-Gateway **Other Providers** capability is the authority for provider credential custody, application-level credential lifecycle and user-delegated provider connections/tokens, subject to its separately reviewed contract.

MusicHub must not store or broker those secrets. It invokes provider APIs through its own adapters using only the credential/authorization capability exposed by a future approved Auth-Gateway contract.

If Auth-Gateway later maintains its own provider catalog, the cross-system mapping, canonical identity and metadata ownership must be defined by that versioned contract. Do not infer or implement a shared identifier, DTO, endpoint, claim, token format or lifecycle from this design. No Auth-Gateway or AI-Gateway repository change is part of this work.

### Effective provider availability

A provider capability is available to a consumer application only when all of these conditions hold:

1. The MusicHub provider definition exists and is globally enabled.
2. The provider declares the requested capability.
3. The consumer application is active and has an enabled grant for that provider.
4. The grant includes that capability.
5. A registered runtime adapter implements the corresponding executable Application operation.

Provider metadata or a database declaration never creates executable adapter support. The runtime adapter remains code-controlled and capability-specific.

## 3. Proposed relational model

Use PostgreSQL through the existing Infrastructure persistence boundary. This is the owner-approved logical model; exact EF Core mappings, key types, migrations and index names belong to the implementation review.

### ProviderDefinition

- Stable `ProviderKey`, unique and immutable after creation.
- Display name and optional public website (HTTPS only).
- Global enabled state.
- Created/updated timestamps and actor identifiers.
- Concurrency version.

A provider key is a stable adapter/configuration identity, not an endpoint supplied by an administrator. Persist it in canonical lowercase and enforce provider_key = lower(provider_key) with a database check constraint plus a unique key. Normalize input before persistence and reject malformed/non-canonical values. Do not allow changing it after creation; create a replacement definition and migrate grants deliberately if a key must change.

### ProviderCapability

- Provider definition foreign key.
- Capability key, constrained to a capability known to the MusicHub application/runtime.
- Unique `(ProviderDefinitionId, CapabilityKey)`.

The initial known capability vocabulary remains `artists.search`, `releases.search` and `tracks.search`. Adding a capability requires application/runtime support and tests. Inserting an arbitrary string through administration must not make an unsupported operation available.

### ConsumerApplication

- Immutable internal `ConsumerApplicationId`.
- Display name and lifecycle state.
- Created/updated timestamps and concurrency version.

A grant targets this stable MusicHub record, never an arbitrary string copied from a request or an unqualified OIDC `client_id`.

### ConsumerApplicationIdentityBinding

Model trusted external application identities as an explicit child/association:

- Immutable binding ID and `ConsumerApplicationId` foreign key.
- Trusted `IssuerAuthority`.
- Exact external application/client identifier as established by the reviewed identity contract.
- Creation metadata and revocation lifecycle (including nullable `RevokedAt`).

Allow multiple active bindings for one MusicHub consumer application when the approved integration requires them. Enforce uniqueness of the exact active `(IssuerAuthority, ExternalApplicationIdentifier)` pair so one external identity cannot resolve ambiguously to multiple MusicHub applications. A PostgreSQL partial unique index on those columns with revoked_at IS NULL preserves revoked history while allowing a replacement active binding. Revocation is terminal for a binding; a replacement binding is created when an identity must be re-established.

The exact issuer representation, normalization/canonicalization rules, external identifier semantics, claim names, audience and token validation remain unresolved until a versioned Auth-Gateway contract is reviewed. Store and compare the values according to that contract; do not invent case folding, URI normalization or claim extraction rules in advance.

### ApplicationProviderGrant

- `ConsumerApplicationId` foreign key.
- `ProviderDefinitionId` foreign key.
- A single lifecycle status: `Enabled`, `Disabled` or `Revoked`.
- `RevokedAt`, populated if and only if status is `Revoked`.
- Created/updated timestamps and actor identifiers.
- Concurrency version.
- Unique `(ConsumerApplicationId, ProviderDefinitionId)`.

A grant may move between Enabled and Disabled. Either state may transition to Revoked. Revoked is terminal and cannot be re-enabled; a new grant must be created if access is later approved again. Do not add a second enabled boolean that can contradict the status. The EF model maps the status as a string enum and adds a database check constraint requiring RevokedAt if and only if status is Revoked; terminal transition enforcement remains a future command/authorization behavior.

### ApplicationProviderGrantCapability

Store:
- `GrantId`.
- `ProviderDefinitionId`.
- `CapabilityKey`.
- Unique `(GrantId, CapabilityKey)`.

Enforce provider/capability consistency in PostgreSQL, not only in Application validation:

- Add a unique candidate key on `ApplicationProviderGrant(Id, ProviderDefinitionId)`.
- Retain the unique key on `ProviderCapability(ProviderDefinitionId, CapabilityKey)`.
- Add a composite foreign key from `ApplicationProviderGrantCapability(GrantId, ProviderDefinitionId)` to `ApplicationProviderGrant(Id, ProviderDefinitionId)`.
- Add a composite foreign key from `ApplicationProviderGrantCapability(ProviderDefinitionId, CapabilityKey)` to `ProviderCapability(ProviderDefinitionId, CapabilityKey)`.

These relationships make it impossible for a grant-capability row to pair a grant for one provider with a capability declared only by another provider. Application validation should still return a clear domain/API error; it supplements rather than replaces database integrity.

The EF Core model uses alternate keys for both referenced pairs and carries ProviderDefinitionId on the grant-capability row so both composite foreign keys can be generated by a future migration.

### ProviderRegistryAuditEntry

Append-only administrative history:
- Audit entry ID and UTC timestamp.
- Actor subject from the trusted authenticated principal.
- Action and target type/stable target identifier.
- Correlation/trace identifier.
- Sanitized before/after snapshots or a structured field-change set.
- Optional administrator-supplied reason.

Use an explicit allowlist of auditable fields. Never serialize whole entities by default. Exclude credentials, access tokens, authorization headers, secret values, raw provider responses and unnecessary personal data.

## 4. Trusted identity and authorization boundary

The API resolves a consumer application only from a validated authenticated principal and a server-side lookup against active `ConsumerApplicationIdentityBinding` records. It never accepts the effective consumer application ID as authorization evidence from a caller-supplied body, query string or route value.

Administrative operations require a dedicated server-side authorization policy consuming an administrator permission/role from a trusted, validated principal or a reviewed server-side authorization decision.

The following are prohibited:
- Trusting caller-supplied consumer IDs, `IsAdmin`, roles, permissions or provider grants.
- Treating possession of an application client identifier as administrative authority.
- Exposing management endpoints while consumer authentication remains the current closed-by-default placeholder.
- Assuming that Auth-Gateway's OIDC identity-provider allowlist is the MusicHub provider registry or grants MusicHub administration rights.

The exact Auth-Gateway issuer, audience, claims/permissions, token semantics, service-to-service model and administrator bootstrap remain separate cross-project gates. Until the relevant contract is reviewed and implemented, no production administrative write endpoint should be exposed. This design does not modify or advance Auth-Gateway work.

## 5. Application and API boundaries

Keep Application ports independent of persistence:
- Provider registry query/access interfaces for Discovery and consumer-visible catalog.
- Administrative command/query interfaces for provider definitions and application grants.
- A unit-of-work/audit abstraction used by administrative mutations.

Infrastructure implements these ports with EF Core/PostgreSQL. API vertical slices handle validation, authorization, mapping and HTTP semantics. Do not leak EF entities or DbContext into Contracts, Client, Blazor or Web.

Candidate administrative routes, subject to later API review:
- `GET /api/v1/admin/providers`
- `POST /api/v1/admin/providers`
- `GET /api/v1/admin/providers/{providerKey}`
- `PUT /api/v1/admin/providers/{providerKey}`
- `POST /api/v1/admin/providers/{providerKey}/enable`
- `POST /api/v1/admin/providers/{providerKey}/disable`
- `GET /api/v1/admin/applications/{consumerApplicationId}/grants`
- `PUT /api/v1/admin/applications/{consumerApplicationId}/grants`
- `GET /api/v1/admin/audit`

These are route candidates only, not approved public contracts. Apply pagination, filtering, validation problem details, authorization and concurrency semantics consistently. Use ETag/If-Match or an equivalent explicit version contract for updates.

The existing `GET /api/v1/providers` remains a consumer-scoped view and must not become an administrative listing endpoint.

## 6. Lifecycle, consistency and revocation

- Provider keys and capability keys are normalized and validated server-side.
- Provider websites, when present, are HTTPS descriptive metadata and are never used as arbitrary adapter endpoints.
- Prefer disable/revoke over hard delete. A provider definition referenced by grants or audit history is retained. Any future archival/purge policy must be explicit and preserve audit requirements.
- Use optimistic concurrency so stale edits return a conflict instead of silently overwriting newer changes.
- A committed provider disable, application disable or grant disable/revocation must affect every authorization evaluation that begins after the transaction commits.
- Do not rely on an unbounded positive authorization cache. If caching is introduced, it must use a versioned policy state and reliable invalidation so committed revocations cannot remain effective in cache.
- A request that was already authorized before the state change committed may complete in flight; requests evaluated after commit must observe the new state and be denied where applicable.
- Read paths project only metadata/capabilities visible to the authenticated consumer; never expose the entire registry through the public catalog endpoint.

## 7. Atomic audit and database privilege boundary

Each administrative state mutation and its audit append form one atomic unit of work in a single PostgreSQL transaction. If either the state mutation or audit append fails, the entire transaction rolls back. Do not return success or publish a committed state change if the audit record was not persisted.

Enforce append-only behavior at the database privilege boundary:

- The application runtime database role may read and insert audit rows as required by the authorized API.
- It must not have UPDATE, DELETE or TRUNCATE privileges on the audit table and must not own the table/schema.
- Schema ownership and migration privileges belong to a separate deployment/migration role, not the application runtime role.
- Do not expose an application API or background job that mutates/deletes audit history.

Tests must connect using the actual restricted runtime role and verify that INSERT/SELECT work while UPDATE/DELETE/TRUNCATE fail. Also test that an audit insert failure rolls back the associated registry mutation.

Define audit retention, access review, backup and restore policy before production. Retention must not silently weaken the append-only requirement.

## 8. Configuration-to-database authority transition

PostgreSQL becomes the **single authoritative runtime source** for provider definitions, capabilities, application grants and effective registry policy after an explicit cutover.

The transition is controlled:
1. Capture and retain a versioned snapshot of the current configuration-backed registry inputs.
2. Validate the complete import, including provider keys, capability declarations, grants and cross-references, before cutover.
3. Apply a controlled, auditable import/migration into PostgreSQL and verify the resulting counts and relationships.
4. Switch the runtime registry implementation to PostgreSQL only after the import has passed validation.
5. Keep the source snapshot as migration evidence, not as a second live authority.

Configuration may provide initial bootstrap data only through an explicit, idempotent, insert-only seed/import operation. It must never overwrite an existing administrator-managed provider, capability, application binding or grant. A conflicting seed must fail with a diagnostic requiring explicit reconciliation; it must not silently choose a winner.

After cutover:
- No read-only configuration overlay is supported.
- Runtime configuration reloads do not modify or override database-managed registry state.
- The application does not fall back to stale configuration if PostgreSQL is unavailable; it fails closed and reports the registry dependency failure.
- Rollback uses a verified database restore or a forward repair. Returning to configuration-backed operation requires exporting and reconciling all administrator changes first; never silently fall back to the pre-cutover snapshot.

Until the PostgreSQL implementation and cutover are explicitly delivered, PR #4's configuration-backed registry remains the only implemented runtime source.

## 9. Security, privacy and operations

- Store no provider secrets or OAuth tokens in these tables, audit records or committed appsettings.
- Keep application-level provider credentials distinct from optional user-delegated provider connections.
- Use least-privilege database access; the runtime service must not expose direct database access to UI clients.
- Use UTC timestamps and stable actor subject identifiers; avoid logging tokens or full authorization headers.
- Add health/diagnostic signals for registry database availability without exposing consumer grant details.
- Apply migrations through a controlled deployment process; arbitrary web requests must not run schema migrations.
- Validate database backup/restore, migration rollback strategy and audit retention before production.

## 10. Delivery sequence and remaining gates

1. This logical model has been approved by the project owner. Keep this design PR Draft until its updated content and dependency state have been reviewed.
2. Re-review the stacked EF Core model in PR #6 against the composite foreign keys, identity-binding entity, grant lifecycle and audit privilege requirements in this document.
3. Resolve the remaining Auth-Gateway consumer identity and administrator authorization contract only when that repository publishes a versioned contract; do not change Auth-Gateway from this MusicHub work.
4. Approve exact EF Core mappings, database constraints, migrations, configuration import/seed behavior and database-role tests before implementing the PostgreSQL runtime source.
5. Implement protected administrative API slices only after trusted authorization is available.
6. Implement typed Client contracts and the JavaScript-free MudBlazor administration UI.
7. Validate migrations, concurrency, audit atomicity, access isolation, revocation consistency and CI; later perform Docker/Aspire integration validation.

Until these gates are satisfied, PR #4's configuration-backed foundation remains the only implemented Provider Registry source, with empty defaults and closed-by-default consumer authentication. PR #5 is a design proposal; PR #6 is not approved for merge or production use by this logical-model approval.


## 11. PR #6 model implementation status — 2026-12-24

Draft PR #6 is being updated against this approved design. The current implementation branch contains EF Core model mappings and model-level tests for:

- Composite grant-capability foreign keys: (GrantId, ProviderDefinitionId) references the grant/provider candidate key, and (ProviderDefinitionId, CapabilityKey) references the provider/capability alternate key.
- ConsumerApplicationIdentityBinding as a separate entity with issuer authority, exact external application identifier, owning consumer application, creation time and nullable revocation timestamp. A partial unique index applies only to active bindings; issuer/identifier normalization remains deferred to the reviewed Auth-Gateway contract.
- A single ApplicationProviderGrantStatus enum (Enabled, Disabled, Revoked) rather than an enabled boolean plus timestamp. A database check constraint requires a revocation timestamp exactly when the status is Revoked.
- Canonical lowercase provider keys enforced by a PostgreSQL check constraint and unique index. Input normalization and validation remain an Application/API responsibility.
- Model tests inspect the table mappings, composite foreign keys, active identity-binding uniqueness, grant lifecycle metadata/check constraint and provider-key canonicalization constraint.

These are EF model declarations and metadata tests only. No migration has been generated or applied, no PostgreSQL instance has been used to prove the constraints at runtime, and no runtime write path or identity resolution is implemented. In particular:

- The grant's terminal-revocation transition must be enforced by the future command path (or a separately reviewed database trigger); the current check constraint validates row state but cannot prohibit a later update from Revoked back to Enabled by itself.
- The audit append-only guarantee is not implemented by EF mapping. A migration/deployment change must create separate migration-owner and runtime roles, revoke UPDATE/DELETE/TRUNCATE from the runtime role, grant only required SELECT/INSERT, and ensure the runtime role does not own the table/schema. PostgreSQL integration tests must verify the actual privileges and mutation/audit atomicity.
- No write path currently increments application-managed concurrency versions. Concurrency tokens are metadata only until the future persistence commands increment them and stale-write tests are added.

PR #6 remains Draft. The current model work does not authorize migrations, runtime cutover, admin endpoints, Auth-Gateway integration, merge or production use.
