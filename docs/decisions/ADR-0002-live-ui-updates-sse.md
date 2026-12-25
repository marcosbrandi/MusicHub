# ADR-0002: Live UI updates with Server-Sent Events

- Status: Accepted
- Date: 2026-12-25
- Scope: MusicHub Web/Blazor UI and future server-to-browser live updates
- Decision source: Ecosystem-wide owner decision recorded in [Rockpedia ADR-006](https://github.com/marcosbrandi/Rockpedia/blob/517d04823e95cb273717c06bc1007176239eee6d/docs/decisions/ADR-006-live-ui-updates-sse.md)

## Context

MusicHub is an independent provider-integration and discovery service with a Blazor/MudBlazor UI direction and reusable consumer components. Future administration or discovery workflows may need the server to notify a browser that data or operation status changed. Such notifications are one-way; commands and authoritative reads already belong on the HTTP API.

The ecosystem has rejected SignalR because hosting compatibility, infrastructure availability and cost favor a simpler HTTP-based server push model.

## Decision

**SSE is the exclusive approved transport for one-way server-to-browser live updates in MusicHub. HTTP remains authoritative for commands and reads.**

1. Use SSE only when a concrete UI requirement needs server-initiated updates. This ADR does not require a stream in the current scaffold.
2. Keep all client-to-server commands and authoritative queries on the existing HTTP API.
3. Send small, non-sensitive status or invalidation events, not full provider credentials, secret configuration, catalog snapshots or authoritative business records.
4. Authenticate and authorize each stream independently. Respect consumer/application boundaries and user/admin scope; do not treat UI visibility as authorization.
5. On initial connection and reconnection, refetch authoritative state over HTTP. Durable replay is not implied.
6. Bound subscriber queues, coalesce replaceable notifications, send heartbeats and configure reverse proxies to flush SSE responses without buffering.
7. Prefer .NET streaming APIs for Blazor clients. Do not introduce custom JavaScript when a practical .NET implementation exists.
8. Do not add SignalR hubs, client packages, negotiation endpoints, backplanes, adapters, fallbacks or rollback paths.
9. A future implementation must validate reconnect behavior, authorization, resource bounds, proxy flushing and component disposal/lifecycle behavior.

## Consequences

- Future one-way live UI features use SSE + HTTP.
- MusicHub remains a provider integration/discovery API, not a playback or streaming service; this ADR does not change that boundary.
- No SSE endpoint or runtime behavior is introduced by this documentation-only adoption.

## Current implementation assessment

A default-branch code search for `SignalR` returned no matches on `master` at `fb6bfdb0fa009855cebebf386c322161ebb3f6da`. This is evidence only for the searched default-branch code.

No SignalR migration is currently identified from that search, and no live-update implementation is claimed.
