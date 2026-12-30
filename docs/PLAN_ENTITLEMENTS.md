# PLAN ENTITLEMENTS — VYRON

> Status: DRAFT — matrix is PROPOSED/OPEN and needs owner approval (decision D-04); no assumption below is approved scope · Last updated: 2026-12-17 · Source: Master Prompt §5, §6, mandatory-access-control addendum

## 1. Engine design (PROPOSED)
- Every feature has a unique ID `<module>.<area>.<capability>` (e.g. `pos.sale.create`).
- Plans, features and entitlements are data (owner-configurable), versioned, and cached with invalidation on plan change.
- Evaluation inputs: account status · active plan · feature entitlement + dependencies · user role/permission · store scope · tenant ownership. Missing rule ⇒ **deny**.
- Each protected endpoint declares its feature ID; an architecture/integration test fails the build if one does not.
- Locked-feature responses return a stable code (e.g. `FEATURE_REQUIRES_HIGHER_PLAN`) with no protected data.
- No prices exist in plan definitions.

## 2. Draft feature matrix
`Src` = **P** explicit in prompt · **A** assumption by me, needs approval.

| Feature ID (draft) | START | GROW | ELITE | Src |
|---|:-:|:-:|:-:|:-:|
| catalog.product.basic / catalog.category.manage | ✔ | ✔ | ✔ | P |
| pos.sale.create / pos.scan.barcode / sales.invoice.basic | ✔ | ✔ | ✔ | P |
| pos.discount, pos.return, pos.payment.split, pos.receipt.print | ✔ | ✔ | ✔ | A |
| inventory.stock.basic | ✔ | ✔ | ✔ | P |
| crm.customer.basic · crm.debt.basic | ✔ | ✔ | ✔ | P / A (debts) |
| purchasing.supplier.basic | ✔ | ✔ | ✔ | P |
| reports.basic · reports.export.csv | ✔ | ✔ | ✔ | P / A (csv) |
| staff.account.basic · staff.permission.basic | ✔ | ✔ | ✔ | P |
| sync.offline.pos (offline POS) | ✔ | ✔ | ✔ | A |
| purchasing.order.advanced (PO, receiving, supplier payments, reorder) | – | ✔ | ✔ | P |
| finance.expense.manage | – | ✔ | ✔ | P |
| finance.report.advanced | – | ✔ | ✔ | P |
| inventory.advanced (counts, valuation, turnover, expiry, batch/serial, variants) | – | ✔ | ✔ | P / A (which items) |
| inventory.warehouse.manage (multi-warehouse, intra-store transfers) | – | ✔ | ✔ | P |
| staff.permission.advanced · staff.attendance | – | ✔ | ✔ | P / A (attendance) |
| analytics.advanced · reports.export.advanced (PDF/Excel) | – | ✔ | ✔ | P |
| hardware.scale · hardware.label_printer | – | ✔ | ✔ | A |
| crm.loyalty (optional module) | – | ✔ | ✔ | A |
| tenancy.multistore.manage (more than one store) | – | – | ✔ | P |
| dashboard.unified · reports.consolidated · analytics.crossstore.compare | – | – | ✔ | P |
| inventory.transfer.interstore | – | – | ✔ | P |
| ai.customer.assistant | – | – | ✔ | P |
| staff.performance.evaluate | – | – | ✔ | P |
| bi.advanced · forecast.advanced | – | – | ✔ | P |

Ambiguity: GROW lists "advanced analytics" while ELITE lists "advanced BI" and "forecasting and advanced analytics" — the boundary must be defined (C-05).
Branch handling is undecided (C-06/D-05): proposal = START has one implicit branch/warehouse; GROW may add branches/warehouses within its single store; ELITE adds stores.

## 3. Plan change semantics (PROPOSED)
- Upgrade: new entitlements effective immediately, or at a scheduled activation time; audited.
- Downgrade: data is never deleted. Features above the new plan become **read-only** (view history, no create/edit/export/operate) or **locked** where read access itself is plan-gated. Cached entitlements are invalidated at once.
- ELITE → GROW/START with several stores: owner must designate the single active store; the others become **frozen read-only** (decision D-06). Offline devices of frozen stores cannot upload new operations.
- Each change records old plan, new plan, acting owner, timestamp, reason.

## 4. Mandatory acceptance tests (from the addendum) — all currently NOT EXECUTED
| ID | Test |
|---|---|
| T-ENT-01 | START cannot access GROW features |
| T-ENT-02 | START cannot access ELITE features |
| T-ENT-03 | GROW cannot access ELITE features |
| T-ENT-04 | ELITE can access every included feature |
| T-ENT-05 | Direct API calls cannot bypass plan restrictions |
| T-ENT-06 | Direct URLs cannot bypass plan restrictions |
| T-ENT-07 | Altering frontend state or local database cannot bypass restrictions |
| T-ENT-08 | Downgrade removes higher-plan permissions |
| T-ENT-09 | Upgrade grants the new plan's permissions |
| T-ENT-10 | Existing data is preserved after downgrade |
| T-ENT-11 | Tenant and store isolation remains enforced (incl. foreign store IDs in requests) |
| T-ENT-12 | Every protected endpoint declares a feature ID (meta-test) |

The entitlement system must not be marked complete until these have actually run and results are recorded in `TEST_RESULTS.md`.

## 5. Locked-state UX (PROPOSED, UI ONLY)
- Navigation: locked items stay visible with a lock icon and the required plan (alternative: hidden; owner setting). Opening one shows a locked card: feature name, plan required, no counts, previews or record names.
- Read-only after downgrade: views remain, create/edit/export/operate controls are removed or disabled with the reason "Not included in your plan".
- Frozen stores (D-06): banner "This store is read-only on your plan"; offline devices cannot upload new operations.
- The preview's START/GROW/ELITE switch demonstrates these presentations only. Enforcement is backend-only and is verified by T-ENT-01…12, which are still NOT EXECUTED.

## 6. Machine-readable catalog and verification (2026-12-20)
`backend/entitlements/catalog.v0.json` is the single source for plans, features, dependencies and downgrade modes (39 features: 18 START, 30 with GROW, 39 with ELITE; still PROPOSED until D-04). `scripts/gen_seed_sql.py` generates the PostgreSQL seed from it; the preview's plan screen embeds the same list; the C# engine loads the same file.
Executed here (Python): `scripts/validate_entitlements.py` — catalog invariants (unique ids, valid dependencies, no higher-plan dependency, no cycles, nested plans, one store for START/GROW), parity between this document's matrix and the catalog, and a **reference model** of the decision pipeline run against T-ENT-01…04 and 08…12 (403 checks, 0 failed).
Written but NOT COMPILED/EXECUTED: the C# `EntitlementEngine` and its xUnit tests (`backend/tests/Vyron.Entitlements.Tests`). T-ENT-05, 06, 07 (direct API, direct URL, tampered client state) need integration tests against the running API and are NOT MODELED.
