# PostgreSQL Migrations, Runtime Roles and Audit Integrity — Technical Specification

**Status:** Proposed technical specification only. No migration, schema, role, trigger, PostgreSQL integration test or runtime cutover is implemented by this document.  
**Date:** 2026-12-24  
**Depends on:** Owner-approved logical design in [Provider Registry — Persistence and Administration Design](provider-registry-persistence-admin.md) (Draft PR #5) and EF Core model proposal in Draft PR #6.

## 1. Purpose and boundaries

This document makes the PostgreSQL implementation gates concrete without changing the reviewed EF Core model or introducing runtime persistence.

It specifies:
- Initial schema migration and controlled migration execution.
- Separate migration/ownership and application runtime database identities.
- Database-enforced append-only audit privileges.
- Atomic registry mutation plus audit append.
- Terminal revocation for grants and consumer identity bindings.
- Real PostgreSQL integration-test requirements.
- Explicit, insert-only configuration import and cutover gates.

It does not generate or apply migrations, create roles/tables/indexes/triggers, implement a PostgreSQL repository, switch runtime registry sources, define Auth-Gateway claims or administrator permissions, expose admin endpoints, or authorize production deployment/cutover. PR #4's configuration-backed registry remains the only implemented runtime registry source.

## 2. Schema and migration requirements

### 2.1 Initial schema

The first migration must materialize the EF Core model reviewed in PR #6. Expected table names:

- `provider_definitions`
- `provider_capabilities`
- `consumer_applications`
- `consumer_application_identity_bindings`
- `application_provider_grants`
- `application_provider_grant_capabilities`
- `provider_registry_audit_entries`

Preserve the model's primary/foreign/alternate keys, check constraints, unique indexes, partial-index predicates, JSONB audit payload and concurrency-token columns. Review generated SQL against the model; successful migration generation alone is not proof of correctness.

Required invariants:
- Provider keys are persisted in canonical lowercase form.
- Grant-capability rows reference the same provider as both their grant and declared capability, using the two composite foreign keys.
- At most one non-revoked grant exists per consumer-application/provider pair, using the partial unique index filtered to `status <> 'Revoked'`.
- Revoked grant rows remain as history and release the current grant slot.
- Active identity bindings are unique by exact `(issuer_authority, external_application_identifier)`; revoked history is retained.
- Grant status and `revoked_at` agree with the existing check constraint.
- No provider credentials, OAuth tokens, arbitrary endpoint configuration or secrets are added to registry tables.

### 2.2 Migration execution and rollback

Schema changes are applied only by a controlled deployment/migration identity. Application startup and web requests must not apply migrations automatically.

Implementation sequence:
1. Review the exact EF model and migration diff, including generated SQL and PostgreSQL-specific partial-index predicates.
2. Generate the initial migration and verify the model snapshot.
3. Apply it to a disposable empty PostgreSQL database using the migration identity.
4. Verify expected tables, columns, types, constraints, indexes and ownership.
5. Run PostgreSQL integration tests using the restricted runtime identity.
6. Test upgrade from the immediately preceding supported schema version whenever an existing deployed schema exists.
7. Record migration ID, source SHA, PostgreSQL version, workflow/command, result and test setup in the PR and project history.

Do not describe a data-dropping down migration as a safe operational rollback. Prefer a forward corrective migration or verified database restore. Any destructive down migration requires separate data-loss analysis and explicit approval.

### 2.3 Bootstrap and import

Configuration import is an explicit operation, not an implicit startup overlay:
- Validate the complete input before writing.
- Use an idempotent insert-only path; never overwrite administrator-managed records.
- Conflicts involving providers, capabilities, applications, identity bindings or grants fail with diagnostics and require explicit reconciliation.
- Import state and its audit evidence atomically where the imported state is auditable.
- Retain a versioned source snapshot and reproducible import report.
- Do not switch runtime reads to PostgreSQL until counts, relationships, uniqueness and effective availability are verified.

## 3. Database identities and privileges

### 3.1 Separate migration ownership from runtime

Exact role names and credential delivery remain deployment decisions; privilege separation is mandatory.

**Migration/owner identity**
- Owns the application schema/objects or receives the minimum DDL privileges required.
- Applies reviewed migrations and manages roles, grants, constraints and triggers through controlled deployment.
- Is never used by the running API, Web app, background tasks or ordinary health checks.
- Receives credentials through deployment secret management, never committed configuration.

**Runtime identity**
- Is a non-owner role with no schema ownership and no membership path that permits assuming the migration/owner identity.
- Receives only schema USAGE and table/sequence privileges required by implemented runtime operations.
- Has no CREATE privilege on the application schema and cannot alter/drop objects or grant privileges.
- Has no UPDATE, DELETE or TRUNCATE privilege on `provider_registry_audit_entries`.
- Must not inherit broader privileges through PUBLIC, role memberships, default privileges or deployment configuration.

A provisioning identity may create database roles where required by the platform, but must not be used as the application connection identity.

### 3.2 Audit-table privileges

The runtime identity may receive SELECT for an implemented authorized audit-query path and INSERT for audit appends in mutation transactions. It must not receive UPDATE, DELETE, TRUNCATE, ownership or DDL privileges on the audit table/schema.

Review effective privileges, not only explicit GRANT statements. Account for PUBLIC grants, inherited memberships, default privileges and ownership. Runtime must not be a superuser or table owner.

Privileges are the primary enforcement boundary. A trigger rejecting UPDATE/DELETE may provide defense in depth, but cannot replace privilege tests and must not be represented as protection against owners/superusers. TRUNCATE must be denied by privileges; a row trigger is not a substitute.

Audit retention, archival, legal deletion, backup and restore remain separate policy decisions. No retention job may silently grant the runtime identity mutation rights.

## 4. Append-only audit and transaction atomicity

Every administrative state mutation requiring audit writes the business state and its audit entry in the same PostgreSQL transaction:

1. Begin one unit of work/transaction.
2. Apply the validated state mutation.
3. Append a sanitized audit entry with actor, action, target, UTC timestamp, correlation identifier and allowlisted changes.
4. Commit only after both writes succeed.
5. If either write fails, roll back both and return failure; never report a mutation as successful without its audit entry.

Use an explicit field allowlist. Exclude credentials, tokens, authorization headers, secret values, raw provider responses and unnecessary personal data. Do not serialize whole entities by default.

Do not publish success responses or external side effects before commit. If future events are required, design a transactional outbox separately.

## 5. Terminal revocation invariants

The EF row check validates the current grant status/timestamp; it does not prevent a later update from reactivating a revoked row. Likewise, it does not prevent clearing a revoked identity binding's timestamp.

Before runtime writes are enabled:
- Grants may transition between Enabled and Disabled, or from either state to Revoked.
- A Revoked grant cannot return to Enabled/Disabled; its revocation timestamp cannot be cleared or replaced.
- An identity binding may transition from active to revoked.
- Once `revoked_at` is set on an identity binding, it cannot be cleared or changed to reactivate the binding.
- Re-establishment requires a new row, preserving revoked history.

A database trigger is preferred if multiple write paths or direct SQL can bypass the Application command layer. If terminality is enforced only in commands, prove that no alternate writer, seed/import path or maintenance task can reactivate records. The implementation PR must choose and justify the enforcement point.

Terminality is separate from partial uniqueness: the index controls concurrent current-grant uniqueness; terminality controls legal state transitions.

## 6. PostgreSQL integration-test specification

Use a real PostgreSQL instance, not EF InMemory or SQLite, for privileges, partial indexes, triggers, JSONB and transaction behavior. An ephemeral container or isolated PostgreSQL CI service is acceptable. Never use production credentials/data.

### 6.1 Migration and relational integrity

Against a clean database:
- Apply migrations with the migration identity.
- Verify all expected tables, columns, types, constraints and indexes.
- Verify the partial unique index predicate is equivalent to `status <> 'Revoked'`.
- Verify composite foreign keys reject a grant-capability row pairing a grant with another provider's capability.
- Verify duplicate active identity bindings are rejected, while revoked history permits a replacement binding.
- Verify one Enabled/Disabled grant occupies the application/provider slot, a second non-revoked grant is rejected, and a new grant can be inserted after revocation while history remains.
- Verify invalid provider-key casing and invalid grant status/revocation combinations are rejected.

### 6.2 Runtime privilege tests

Use a separate connection authenticated as the actual restricted runtime identity. A privileged setup connection may provision test roles/fixtures, but assertions must execute as runtime.

Verify:
- Required application table operations succeed only where granted.
- Audit SELECT/INSERT succeed when those operations are enabled.
- Audit UPDATE/DELETE/TRUNCATE fail with PostgreSQL insufficient-privilege SQLSTATE `42501`.
- Runtime cannot CREATE in the application schema, alter/drop tables, change grants, assume migration identity or become owner.
- Effective-privilege inspection detects no PUBLIC or inherited-role bypass.

### 6.3 Atomicity tests

- Force audit INSERT failure after a valid registry mutation is staged; verify the registry mutation rolls back.
- Force registry mutation failure; verify no audit row commits.
- Verify a successful mutation commits exactly one corresponding audit record.
- Verify audit data contains only allowlisted fields and excludes secret/token-shaped test values.
- Verify rollback leaves no partial state visible to a separate connection.

### 6.4 Lifecycle and concurrency tests

- Attempt to reactivate a revoked grant; verify rejection.
- Attempt to clear/change a revoked identity binding timestamp; verify rejection.
- Verify replacement grant creation succeeds only after revocation.
- Verify concurrent attempts to create a second non-revoked grant cannot both commit.
- Verify stale-version updates fail without overwriting newer state.
- Verify authorization evaluations beginning after a committed disable/revocation observe the new state; in-flight behavior follows the approved logical design.

### 6.5 CI evidence

The implementation PR must run restore/build, existing unit/API tests, PostgreSQL integration tests, migration application from an empty database, and restricted-role privilege plus audit atomicity tests. Record exact tested SHA, PostgreSQL image/version, workflow run, test counts and outcome. EF model metadata tests do not prove PostgreSQL constraints or privileges.

## 7. Definition of done and remaining decisions

Implementation is not complete until:
- Migration matches the approved EF model and its SQL is reviewed.
- Schema creation/upgrades succeed using the migration identity.
- Runtime identity is a non-owner with only required privileges.
- PostgreSQL tests prove audit SELECT/INSERT and reject UPDATE/DELETE/TRUNCATE for runtime.
- Mutation and audit append are atomic under failure injection.
- Grant and identity-binding revocation are terminal across supported write paths.
- Composite foreign keys, uniqueness, check constraints and concurrency are verified in PostgreSQL.
- Configuration import is explicit, insert-only, idempotent and conflict-failing.
- Runtime cutover remains separately gated by authorization, operations, backup/restore and owner approval.
- Exact-head CI succeeds and evidence is recorded.

Passing these gates does not authorize production cutover. The owner must separately approve the runtime repository, identity/authorization contract, deployment credentials, import plan, rollback/restore procedure and cutover.

Resolve in the implementation PR rather than guessing here: exact role names and secret provisioning; PostgreSQL/CI image version; trigger versus command-path terminality; audit actor contract and field schema; identifier generation and sequence privileges; migration naming/deployment command; and whether audit SELECT is enabled initially or deferred until an authorized query slice exists.

This document remains a proposed technical specification only.
