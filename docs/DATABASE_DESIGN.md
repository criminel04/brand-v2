# DATABASE DESIGN — VYRON

> Status: DRAFT — principles and domain map only; no schema exists · Last updated: 2026-12-17 · Source: Master Prompt §20, §7, §18
> The complete schema is a Phase 3 deliverable and must be documented before large-scale implementation.

## 1. Conventions (PROPOSED)
- PostgreSQL, one schema per module; snake_case; `uuid` primary keys (UUIDv7 for client-created rows); `timestamptz` in UTC (business time zone Africa/Algiers is presentation only).
- Common columns: `id`, `customer_id` (tenant), `store_id` where applicable, `created_at`, `created_by`, `updated_at`, `row_version`.
- Money `numeric(19,4)`; quantities `numeric(19,6)`; never `float`/`double`.
- Foreign keys always; unique constraints that include the tenant where uniqueness is tenant-scoped.
- Soft state via status columns; hard deletes only for non-business data; business records are reversed, not deleted.
- Migrations: forward-only, reviewed, applied by a dedicated migration job; every migration tested on a copy before staging.

## 2. Domain map
| Area | Entities (initial list from §20) |
|---|---|
| Identity | users, credentials, sessions, mfa_factors, login_history |
| Tenancy | customers, stores, branches, warehouses, employees, roles, permissions, role_assignments |
| Plans | plans, features, plan_entitlements, subscriptions, subscription_history |
| Provisioning | account_requests, username_reservations (incl. tombstones), provisioning_events |
| Catalog | products, product_variants, categories, barcodes, units, batches, serials, price_history |
| Inventory | stock_movements (append-only), stock_snapshots, stock_counts, transfers |
| Sales | sales, sale_items, returns, payments, receipts, cash_sessions |
| Purchasing | suppliers, purchase_orders, purchase_receipts, supplier_payments |
| CRM | customers_contacts (end customers), customer_balances, debt_payments |
| Finance | journal_entries, journal_lines, accounts, expenses, cash_reconciliations |
| AI | ai_providers (encrypted credentials), ai_usage, ai_conversations, ai_action_proposals, ai_approvals |
| Platform | audit_log (append-only), notifications, sync_operations, sync_devices, backup_records |

## 3. Requirements that drive constraints
- **Username uniqueness** (§7): unique index on a normalized username, including closed accounts (tombstones); concurrent creation must fail safely on the constraint, not in application code.
- **Audit immutability** (§18): application role has INSERT-only on `audit_log`; no UPDATE/DELETE grants; consider a hash chain for tamper evidence.
- **Plan history** (§6.4): every plan change stores old plan, new plan, acting owner, timestamp, reason.
- **Downgrade** (§6.5): no record deletion; module state (active/read-only/locked) lives in entitlement evaluation, not in the data.
- **Invoice numbering** (offline + legal): unique per store; gap-free requirement unknown (open question M-04); device ranges proposed.
- **Retention** (§18, §19): archival/retention schedule to be set after legal review; configurable, versioned.

## 4. Not decided yet
Store/branch/warehouse cardinalities (D-05) · costing method scope (D-10) · rounding policy (D-09) · login identifier and username scope (D-08) · whether finance uses full double-entry from day one.

## 5. v0 migration (2026-12-20)
`backend/db/migrations/0001_core.sql` (WRITTEN, NOT EXECUTED): schemas `tenancy`, `plans`, `identity`, `audit`; customers, stores, plans, features and dependencies, subscriptions (one active per customer by partial unique index) and append-only subscription history with a mandatory reason; username reservations with tombstones and users (owner is the only user without a customer); audit log. Row-Level Security is ENABLED and FORCED on tenant tables with a policy on `app.customer_id` (set per transaction by the server) and an explicit `app.scope = 'platform'` path for owner code. The application role cannot UPDATE, DELETE or TRUNCATE the audit log or the plan history. `0002_seed_plans.sql` is generated from the catalog. `backend/db/tests/rls_isolation.sql` asserts tenant isolation, cross-tenant insert blocking, append-only audit and deny-by-default when no tenant is set (NOT EXECUTED).
