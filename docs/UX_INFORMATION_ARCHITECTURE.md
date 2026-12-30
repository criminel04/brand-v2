# UX INFORMATION ARCHITECTURE — VYRON

> Status: PROPOSED — UI ONLY design specification · Last updated: 2026-12-17 · Source: Master Prompt §4, §6, §9, §21 and owner brief of 2026-12-17
> Prototyped in `design/preview/vyron-design-preview.html`: customer Dashboard, POS and locked-state behavior; owner Overview and Account provisioning; empty/loading/error/locked patterns. Every other screen below is **specified, not prototyped**. Plan gating is PROPOSED (PLAN_ENTITLEMENTS matrix awaiting approval).

## 1. Two experiences, never mixed
| | Customer application | Owner Control Center |
|---|---|---|
| Audience | customers and their employees | platform owner only |
| Platforms | Android, iOS, Windows | modern browsers on phone/desktop |
| Navigation | business operations | platform operations |
| Shell | sidebar / rail / bottom bar, "store switcher" for ELITE | ribbon "OWNER · PRIVATE", environment badge, step-up auth for risky actions |
| Routes and builds | own route tree and build target | own route tree and build target (PROPOSED separate targets) |
| Cross-links | none to owner features | none to customer app |
Owner-only functions (plans, provisioning, AI providers, database, security center) never appear in customer navigation, search, settings or error messages.

## 2. Customer application
### 2.1 Navigation
Desktop sidebar groups: **Operate** (Dashboard, Point of sale, Products, Inventory) · **Relationships** (Customers & debts, Suppliers & purchasing) · **Money** (Expenses, Financial reports, Reports & analytics) · **People & places** (Employees, Branches & warehouses) · **Assistant** (AI Assistant) · **System** (Settings, Notifications). Phone bottom bar: Dashboard, POS, Inventory, Customers, More (rest in a sheet). Store switcher at the top of the sidebar for ELITE (single entry for START/GROW). Global search (desktop: command palette `Ctrl/Cmd+K`).
Locked items stay visible with a lock icon and plan name (or are hidden per owner setting); opening one shows the locked card, never data.

Sidebar behavior (preview, 2026-12-19): a floating glass capsule of round icons that expands on the logo button into a labelled panel with search, a light active-item bridge joined to a light rail of context actions, and a plan chip; the active item slides with a spring. On phone it becomes a bottom pill bar. The owner console uses the same component with an "OWNER · PRIVATE" label and its own item list.

### 2.2 Screens
| Screen | Purpose | Desktop layout | Phone layout | Key interactions | Empty · loading · error · locked | Plan (PROPOSED) |
|---|---|---|---|---|---|---|
| Dashboard | business pulse | KPI row (sales, gross profit, cash collected, debts), sales line + prior period, low-stock list, hourly heatmap, alerts; customizable cards | KPI carousel, then stacked cards | date range, store/branch filter, card reorder, tap KPI → report | "No sales yet" · skeleton cards · retry · n/a | START (advanced cards GROW+) |
| POS & sales | fast selling | split: catalog grid + search/scan (60%) / cart (40%); persistent scan input; numpad; hold/resume; customer chip; payment dialog | catalog full screen, cart as bottom sheet with total bar | scan, tap-to-add, qty edit, discount (permission), split payment, return/exchange, receipt print, drawer open | empty cart tip · instant · offline badge not error · permission-locked discount | START |
| Products & categories | catalog | table + category tree side panel + detail drawer; image, barcodes, prices, units, variants | list cards, full-screen editor | create/edit, import/export, bulk edit, barcode generate | "Add first product" · skeleton rows · retry · variants/batch GROW | START (advanced fields GROW) |
| Inventory & stock movements | stock levels and history | levels table, movement ledger tab, count tab, transfers tab, alerts | segmented control for the same tabs | intake, adjustment, count with reconcile, transfer, expiry alerts | "No movements" · skeleton · retry · advanced tabs GROW | START basic, GROW advanced |
| Purchasing & suppliers | buy and pay suppliers | supplier list + detail; PO list; receiving wizard; supplier balance/payments | list → detail screens | create PO, receive goods, record payment, compare suppliers | "No suppliers" · skeleton · retry · POs GROW | START basic, GROW advanced |
| Customers & debts | relationships and balances | customer list + profile (history, balance, payments) | list → profile | add customer, record debt, partial payment, statement | "No customers" · skeleton · retry · loyalty GROW | START |
| Expenses | track costs | table + category summary + add drawer | list + add sheet | add/attach receipt, categorize, recurring | "No expenses" · skeleton · retry · locked card | GROW |
| Financial reports | profit, cash, debts | report picker + period selector + chart/table pairs (waterfall, cash flow) | report list → report | export, compare periods, drill to ledger | "No data for period" · skeleton · retry · advanced locked | basic START, advanced GROW |
| Employees & permissions | people and access | employee table + role editor with permission matrix | list → detail | invite, assign role/store, granular permissions, activity log | "No employees" · skeleton · retry · advanced permissions GROW | START basic, GROW advanced |
| Branches & warehouses | locations | location tree + detail; stock by location | list | add branch/warehouse, assign staff, intra-store transfers | "One location" hint · skeleton · retry · locked | per D-05 |
| Analytics & reports | insight | report library + analytics workspace with chart catalog | report list | filters, saved views, exports (CSV; PDF/Excel by plan) | "No report data" · skeleton · retry · advanced locked | basic START, analytics GROW, BI/forecast ELITE |
| AI Assistant | ask and act with approval | conversation + side panel for proposed actions and sources | full-screen chat, proposal as sheet | ask, view calculation sources, approve/reject proposals | "Ask about your sales" · typing state · temporary-unavailable or "AI service is currently under maintenance." · locked card | ELITE |
| Settings | configuration | sections: business, stores, receipts, taxes (configurable), hardware, language/theme, sync, security | list → section | language, theme, devices, backup export | n/a · skeleton · retry · plan-gated sections | all |
| Notifications | alerts and history | inbox with filters | inbox | mark read, deep link to object | "All caught up" · skeleton · retry · n/a | all |
| Unified multi-store dashboard | compare stores | store cards + comparison charts | stacked | switch store, compare periods | per store · skeleton · retry · locked | ELITE |

Table pattern (all list screens, PROPOSED): search box, filter pills, sortable headers, checkbox selection with a bulk-action bar, pagination footer ("1–5 of 7"), status dot plus text, sticky header on desktop, card rows on phone.

### 2.3 POS specifics
Barcode input is always focused; Enter adds; `F`-keys for hold, discount, pay (desktop); numpad quantity entry; offline state shown as a calm badge with queued-count; payment dialog supports cash with change calculation and split tenders; receipt preview; failure never loses the cart. No decorative animation anywhere on this screen.

### 2.4 Interaction patterns
Undo for reversible edits (toast with Undo, 6 s); confirm dialogs for destructive actions naming the object; irreversible business actions use reversal entries, not deletion, and the UI says so; forms validate inline and keep input on error; every list has search, filter, sort; every long operation shows progress and can be left safely.

## 3. Owner Control Center
### 3.1 Navigation
Groups: **Monitor** (Owner Overview, System health, API monitoring) · **Customers** (Customer management, Account provisioning, Plans & subscriptions, Stores) · **Platform** (Features & entitlements, Database & backups, Maintenance & deployment) · **Security** (Security center) · **Intelligence** (AI providers, VYRON INTELLIGENCE). Phone bottom bar: Overview, Customers, Health, Intelligence, More.

### 3.2 Screens
| Screen | Purpose | Layout | Key interactions · protections | Empty · loading · error states |
|---|---|---|---|---|
| Owner Overview | platform pulse | KPI row (customers, active, suspended, stores), health gauges, API latency distribution, security events, account activity, service alerts | click-through to detail screens | "No customers yet" · skeleton · stale badge with "as of" time |
| Customer management | find and manage accounts | table + detail drawer (plan, status, stores, users, history) | suspend/reactivate need reason; business-data view via support-access session (OPEN D-07), always logged | "No customers" · skeleton · retry |
| Account provisioning | create accounts | stepper Pending → Confirmed → Active; generated username; one-time password display with reveal/copy/auto-clear; plan selection after confirmation | creation and activation are separate audited actions; password never shown again | validation errors inline |
| Plans & subscriptions | assign plans manually | customer list with plan, status, dates; change dialog (upgrade/downgrade/renew/suspend, expiry, notes, reason) | downgrade preview lists features that become read-only; no prices, no payment | "No changes yet" |
| Stores management | stores per customer | store table + detail | freeze/unfreeze with reason | "No stores" |
| Feature & entitlement management | modules and plans | matrix editor (feature × plan), dependency graph, defaults | edits create a draft; publish requires confirmation and audit | "No overrides" |
| Security center | protect the platform | sessions, MFA, login history, suspicious activity, audit log viewer (append-only), policies | step-up auth for policy changes; export audit | "No events" |
| System health | is it up | gauges, resource sparklines, service status, background jobs, sync health | drill to service detail | per-service stale badge |
| API monitoring | performance | latency distribution, error timeline, top endpoints | time window, endpoint filter | "No traffic" |
| Database & backups | data safety | status, connection health, migrations, backup list with verification status, restore workflow, integrity and tenant-isolation checks | restore: typed confirmation + MFA step-up + second confirmation; verify before restore | "No backups yet" in warning |
| AI provider management | configure AI | provider list, add/remove/enable, model selector, test connection, usage and spending caps, fallback | keys write-only (never displayed); enabling a paid provider needs explicit approval; caps are hard stops | "AI service is currently under maintenance." when none configured |
| VYRON INTELLIGENCE | operations assistant | conversation + proposed-action queue | proposals show payload, risk tier, effect; approval bound to payload; AI cannot approve itself; high-risk needs second confirmation | "Not configured" · unavailable state distinct from maintenance |
| Maintenance & deployment | releases and changes | release list, deployment status with health-check result, rollback preparation, maintenance notices | deploy needs confirmation; "success" only after a recorded health check | "No deployments" |

### 3.3 Cross-cutting
Environment badge always visible; every sensitive action ends with an audit confirmation line; destructive actions use typed confirmation; sessions time out visibly; owner screens are phone-usable (single column, large targets, resilient to poor connectivity).

## 4. Permission-locked states
| Cause | Shown | Never shown |
|---|---|---|
| Plan lacks the feature | lock icon, feature name, plan required, no data | counts, previews, names of records |
| Role lacks permission | "You don't have permission to do this" + who can grant it | hidden fields' values |
| Account suspended | page-level banner, read-only where allowed | data of other tenants |
| Frozen store (after downgrade) | "This store is read-only on your plan" | edit controls |
Backend enforcement is authoritative; these states are presentation only.

## 5. Open items
Branch vs store hierarchy (D-05) · downgrade of multi-store accounts (D-06) · owner access to customer data (D-07) · whether locked items are shown or hidden by default (PROPOSED: shown with lock) · Arabic and French copy for all strings (translation review needed).
