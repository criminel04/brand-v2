# TEST RESULTS — VYRON

> Status: ACTUAL EXECUTIONS ONLY — no product behavior has been tested · Last updated: 2026-12-17 (Phase 2 results added) · Environment: authoring sandbox (Ubuntu 24.04, no network, no .NET/Flutter/Docker/PostgreSQL)

## 1. What was executed (Phase 1A)
| # | What | Result |
|---|---|---|
| 1 | `scripts/check_foundation.sh`, first version | 36 passed, 0 failed — **but the secret-pattern scan was defective** (its first pattern began with `-`, so `grep` read it as an option and the scan never matched). The result for that item was not valid. |
| 2 | Negative test on a throw-away copy: removed a doc, added `.env`, put a real-looking value in `.env.example`, added the word "pharmacy" under `backend/` | Script exited 1 and reported 4 failures as intended; it did **not** report a planted private-key file → defect in #1 discovered |
| 3 | Script fixed (`-e "$pat"`); negative test repeated with a planted private-key header and a fake GitHub-token string | Script exited 1 and listed **both** planted files |
| 4 | Final clean run of the fixed script | **36 passed, 0 failed, exit code 0** |
| 5 | Syntax parse (PyYAML / JSON) of `docker-compose.yml`, `.github/workflows/foundation-check.yml`, `.devcontainer/devcontainer.json` (comments stripped) | All parse. Syntax only — not validated by Docker Compose, GitHub Actions or a devcontainer build |
| 6 | WCAG contrast ratios for brand tokens (calculation, results in BRAND_IDENTITY.md) | Computed; this is a calculation, not a UI test |
| 7 | Brand reference image integrity (PNG signature, dimensions, sha256) | Valid PNG, 1672×941, checksum recorded |

## 1b. Phase 2 executions (authoring sandbox)
| # | What | Result |
|---|---|---|
| 8 | WCAG contrast calculation for all token pairs, dark and light | First run found **2 failing pairs**: chart violet `#702BFF` on dark card surface (2.81:1, needs 3:1) and light-theme cyan on the overlay surface (4.47:1, needs 4.5:1). Fixed with a lighter chart violet for dark (`#8A55FF`) and a darker cyan for light (`#066B8A`); recomputed: **0 failing pairs** |
| 9 | Syntax check (`node --check`) of the preview script | OK |
| 10 | Stub-DOM smoke test of the preview script: every tab × 3 languages × 3 plans × 8 customer screens × 13 owner screens | **6,552 renders, no exception, no `undefined`/`NaN` in output** |
| 11 | Same harness, interaction paths: POS add-to-cart ×3, cart totals, Pay clears cart; provisioning Generate → Confirm (password cleared) → Activate → Reset | All paths behaved as specified |
| 12 | XML well-formedness of all 48 SVG files (8 brand + 40 icon) and validity of `tokens.json` | OK |
| 13 | Foundation check extended (identity guards, tagline guard, design assets, no external URLs, UI ONLY label), final clean run | **50 passed, 0 failed, exit 0** |
| 14 | Negative test of the new guards (legacy name in code, wrong tagline, external URL, broken SVG) | Script exited 1 and reported all 4 |
Caveat: #10–#11 use a hand-written stub DOM in Node, **not a browser**. They show the script builds its screens and handles its events without runtime errors; they say nothing about how the screens look, lay out, animate or perform.

## 1c. 2026-12-18 executions
| # | What | Result |
|---|---|---|
| 15 | Logo extraction from the owner's image, visual inspection of the composites | Primary logo clean; first mark crop was wrong (cut arm, fur, wordmark fragments) → mask reshaped twice; final mark inspected before the last notch fix and not re-inspected after it |
| 16 | `node --check` of the new preview script; CSS brace balance | OK / balanced (219 pairs) |
| 17 | Stub-DOM smoke test extended: Brand + Inventory tabs, sort, select, pointer/pointerdown/pointerout handlers, line-chart crosshair path | **7,488 renders, no exception, no `undefined`/`NaN`; interaction paths OK** |
Caveat unchanged: a stub DOM is not a browser.

## 1d. 2026-12-19 executions
| # | What | Result |
|---|---|---|
| 18 | `node --check` of the rebuilt preview script; CSS brace balance | OK / balanced |
| 19 | Stub-DOM smoke test of the rebuilt preview: every tab × 3 languages × 3 plans × 8 customer screens × 13 owner screens; click paths (cart, pay, provisioning, sort, filter, row select, sidebar toggle, navigation, Months/Weeks); area-chart hover and tween; circular-wipe swap | **7,488 renders, no exception, no `undefined`/`NaN`; all paths behaved as specified; wipe callback ran** |
Caveat unchanged: a stub DOM is not a browser; CSS (glass, container queries, `light-dark()`), the sidebar bridge geometry and animation feel are unverified by me.

## 1e. 2026-12-19 (second round)
| # | What | Result |
|---|---|---|
| 20 | Smoke test extended with numeric-consistency assertions: area-chart last month = sales KPI (±1k DA), delta = +8.2%, sales mix sums to 100, customers by plan sums to 48, low-stock list = inventory table, waterfall net = 159, Arabic number run has 7 digit strips and one currency run, debt delta coloured as good | **All assertions pass** (they would throw otherwise) |
| 21 | Same harness: new table paths (filter, page, select one/all/clear, sort), tap-away/Escape/touch handlers, Months/Weeks toggle guard | **7,488 renders, no exception** |
| 22 | Visual check of the three extracted variants on a dark plate (two iterations to remove background haze) | Clean |
Caveat unchanged: a stub DOM is not a browser.

## 2. What the foundation check covers
Required documents present with a status line · brand reference checksum · legacy-name and tagline guards · design assets present, well-formed, self-contained and labeled UI ONLY · no secret-bearing files · no known secret patterns · `.env.example` placeholders · compose password not embedded · pharmacy scope guard outside `docs/`. It tests **repository hygiene only**.

## 3. NOT EXECUTED
Rendering the preview in any real browser or device by me (no screenshots viewed) · visual, usability, keyboard and screen-reader testing · font loading · PNG export of logos · animation performance measurement · Unit, integration, security, tenant-isolation, entitlement (T-ENT-01…12), financial, inventory, offline-sync, AI, UI/E2E, hardware, performance, disaster-recovery tests · Docker Compose start-up · devcontainer build · GitHub Actions run · any build of backend or Flutter apps · any test on a physical device.

## 1f. 2026-12-20
| # | What | Result |
|---|---|---|
| 23 | `scripts/validate_entitlements.py` (catalog invariants, docs↔catalog parity, reference model of T-ENT-01…04 and 08…12) | **39 features, 18/30/39 per plan; 403 checks passed, 0 failed.** Tamper test (a feature depending on a higher-plan feature) → failed as intended |
| 24 | Seed SQL generated from the catalog and compared | In sync; tampered copy detected |
| 25 | Foundation check extended (backend files, no double/float in backend source, RLS forced, audit append-only, migration parentheses) | **73 passed, 0 failed**; three tamper cases detected |
| 26 | Preview smoke test with cross-screen assertions (customers' balances = debts KPI 186,000; a 10,000 payment → 176,000; payment capped at balance; expenses by category = bridge expenses 181; December inflow = cash collected KPI; preview catalog = backend catalog 18/30/39; owner plan change needs a reason and records history) | **All pass; 7,488 renders** |
**NOT COMPILED / NOT EXECUTED:** all C# (`dotnet build`/`test`), the SQL migrations and `rls_isolation.sql` (no PostgreSQL), the backend CI workflow, T-ENT-05/06/07.

## 1g. 2026-12-21
| # | What | Result |
|---|---|---|
| 27 | Bug reported by the owner with a screenshot: digits in ring/dial/donut centres were garbled and italic on a phone. Cause: the rule `.ctr b` also styled the digit cells, and the strips used `<i>` (italic). Fix: digit cells are `<span>`, the rule targets only the direct child, strips upright; card grids use `minmax(0,…)` to stop horizontal overflow | Static checks: no descendant rule can reach digit cells. **Not re-verified in a real browser** |
| 28 | `scripts/audit_chain_reference.py` | 8 entries; edit, delete and reorder all detected; vector written into the C# test |
| 29 | Preview smoke test: employees/permissions (plan lock and toggle), security screen (revoke, filter), SHA-256 chain computed with real WebCrypto equals the Python vector, tamper detected at entry 4, restore verifies | **All pass; 8,424 renders** |
| 30 | Foundation check with the audit-chain checks | see run output; 0 failures required |
**NOT COMPILED:** AuditChain, CredentialGenerator and their C# tests.
