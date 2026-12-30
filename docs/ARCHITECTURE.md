# ARCHITECTURE — VYRON

> Status: DRAFT (Phase 1A) · Last updated: 2026-12-17 · Source: Master Prompt §3, §5, §8, §15, §20
> Nothing here is implemented. "APPROVED" = stated in the prompt. "PROPOSED" = recommendation awaiting owner approval.

## 1. Context
```
 Customer apps (Flutter)            Owner Control Center (web)
 Android · iOS · Windows            private, phone/desktop browser
   │  local SQLite (offline)          │
   └──────────────┬───────────────────┘
                  ▼   HTTPS · REST (+ SignalR for live events)
        ┌──────────────────────────────────────────┐
        │  VYRON Central Backend (modular monolith) │
        │  AuthN → tenant → account status → plan   │
        │  entitlement → RBAC → store scope → logic │
        └───────┬───────────────┬──────────────────┘
                ▼               ▼
          PostgreSQL        AI Gateway ──► provider adapters (Mock by default)
```

## 2. Principles
1. Central, multi-tenant, modular monolith (APPROVED, AD-01/AD-02).
2. Authorization lives in the backend and data layer; the UI only reflects it (APPROVED).
3. Deny by default: an endpoint without a declared feature ID and permission is rejected by a startup check and by a test (PROPOSED).
4. Money is `numeric`, never floating point; financial and stock history is append-only (APPROVED + PROPOSED mechanics).
5. Every consequential action is auditable; AI actions need explicit human approval (APPROVED).
6. No infrastructure is added without a documented need (APPROVED).

## 3. Backend modules (PROPOSED boundaries)
Identity & Access · Tenancy (customers, stores, branches, warehouses) · Plans & Entitlements · Account Provisioning · Catalog · Inventory (stock ledger) · Sales/POS · Purchasing · CRM & Debts · Finance (journal) · Reporting & Analytics · Sync · AI Gateway · Owner Operations (monitoring, backups, deployments) · Audit · Notifications.

Rules: each module owns its tables (own PostgreSQL schema); modules talk only through in-process interfaces or domain events; no cross-module table access; the host composes modules.

Suggested .NET layout (created in Phase 3, not now):
```
backend/src/Vyron.Host
backend/src/BuildingBlocks/{Domain,Application,Infrastructure}
backend/src/Modules/<Module>/{Domain,Application,Infrastructure,Api}
backend/tests/{Unit,Integration,Security,Architecture}
```
An architecture test (e.g. NetArchTest, open source) will enforce the module boundaries.

## 4. Tenancy model (PROPOSED — decision D-05)
```
Customer (tenant, one login identity)
 └─ Store            accounting entity, own ledger, plan scope for START/GROW (1) or ELITE (n)
     ├─ Branch       operational location; POS terminals attach here
     └─ Warehouse    stock location; may serve one or more branches
 Users: customer owner · employees (store/branch-scoped roles)
```
- Every tenant-owned row carries `customer_id`; store-scoped rows also carry `store_id`.
- Defense in depth: (a) request pipeline resolves tenant and store scope from the authenticated principal, never from request parameters; (b) EF Core global query filters; (c) PostgreSQL Row-Level Security keyed on a per-transaction setting; (d) automated cross-tenant tests.
- A consolidated ELITE dashboard aggregates read models per store; it never merges or rewrites store ledgers (§8).

## 5. Request pipeline (PROPOSED)
`Authenticate → resolve tenant/store → account status (Active?) → plan entitlement (feature ID) → role permission → store scope → validate input → handler → audit`. Any failing step returns a non-leaking error (a locked-feature response carries no protected data).

## 6. Money and ledgers (PROPOSED mechanics)
- Money = `numeric(19,4)` + currency code; DZD shown with 2 decimals. Rounding policy fixed and tested (decision D-09).
- Stock: append-only `stock_movement` ledger; on-hand is derived/snapshotted from it; corrections are compensating movements.
- Finance: balanced journal entries; posted entries immutable; reversal/adjustment entries only (§4.9).
- Costing: weighted average first; FIFO later (decision D-10).

## 7. Offline sync — sync-ready by design from Phase 3 (PROPOSED)
Client-generated UUIDv7 IDs · per-device ID and per-store invoice-number ranges · idempotency key on every write · server dedupes retries · inventory/finance sync as *operations* (not row overwrites) · deterministic conflict rules per entity class. Details in `OFFLINE_SYNC_SPEC.md` (Phase 10), but constraints bind Phase 3/5 data models.

## 8. AI gateway (APPROVED flow, PROPOSED internals)
Request → backend authorization → tenant/permission checks → approved data extraction → deterministic calculation → AI interpretation → output validation → response. Actions: AI prepares a structured proposal → backend validates → human approves → backend executes an allowlisted tool → audit → verify. Provider adapters behind one interface; **Mock provider is the default**. See `AI_SYSTEM_SPEC.md`.

## 9. Frontends
- Customer app: Flutter (APPROVED). Offline store: SQLite.
- Owner Control Center: web client; technology not specified in the prompt. **OPEN (D-03).** PROPOSED default: Flutter Web sharing the design system and visualization package; alternative: a separate web stack.
- Customer app and Owner Control Center are separate experiences with separate route trees, navigation and (PROPOSED) build targets, so owner code never ships inside the customer app.
- Shared packages: `vyron_design_system`, `vyron_motion`, `vyron_visualization`, `vyron_hardware`.

## 10. Environments
`development` (local/devcontainer) · `staging` · `production`, separate config and credentials; hosting target undecided (decision D-11). Free-tier hosting suitability for real customer financial data is an open risk (R-02).

## 11. Observability
Structured logs without secrets or credentials; health endpoints; request/error metrics; audit log separate from application logs.

## 12. Decision log
Architecture Decision Records live in `docs/decisions/`. Nothing has been recorded yet beyond the approved decisions above.

## 13. Naming and design assets (Phase 2)
VYRON is the official name of the product (the earlier project name is retired). Design tokens, icon and brand SVGs and the UI-only preview live in `design/` and `assets/`; they are not production code and not wired to any backend. Flutter packages (`packages/vyron_design_system`, `vyron_motion`, `vyron_visualization`) will consume `design/tokens/tokens.json` after the owner approves Phase 2. All design decisions that are not in the master prompt are PROPOSED or OPEN (see DESIGN_SYSTEM, OPEN_QUESTIONS).

## 14. Phase 3 status (2026-12-20)
Written, never compiled: `backend/Vyron.slnx`; `BuildingBlocks` (Money: decimal only, away-from-zero rounding, lossless allocation); `Modules/Entitlements` (catalog loader, deny-by-default engine); `Vyron.Host` (security headers, rate limiting, health, **startup guard that fails if any /api endpoint lacks a feature declaration**). Not started: authentication and MFA, tenant resolution from the token, EF Core and data access, audit writer, account provisioning, the remaining modules.

Added 2026-12-21 (written, not compiled): `AuditChain` and `CredentialGenerator` in BuildingBlocks.
