# CHANGELOG — VYRON

> Status: LIVING DOCUMENT · Last updated: 2026-12-17 (Phase 2 entry added)

## 2026-12-17 — Phase 1A (foundation)
Added: repository structure; README; configuration files (`.gitignore`, `.gitattributes`, `.editorconfig`, `.env.example`, `docker-compose.yml`, `.devcontainer`, `Makefile`, CI workflow); `scripts/check_foundation.sh`; brand reference with checksum; all 25 prompt-listed documents plus IMPLEMENTATION_PLAN, RISK_REGISTER, OPEN_QUESTIONS, ENVIRONMENT_REPORT, COST_REGISTER.
Executed: foundation check (see TEST_RESULTS.md). Not executed: everything else.

## 2026-12-17 — Phase 2: identity corrections and design deliverables (awaiting owner review)
Changed: identity confirmed — VYRON is the new official name of the earlier project (formerly DZ BUSINESS OS); D-00 and C-01 closed; official tagline "Beyond Business. Beyond Control." is the only tagline; unapproved taglines removed; BRAND_IDENTITY rewritten; OPEN_QUESTIONS, PROJECT_MASTER_SPEC, PROJECT_STATUS, IMPLEMENTATION_PLAN, OWNER_CENTER_SPEC, PLAN_ENTITLEMENTS, ARCHITECTURE, RISK_REGISTER updated; DESIGN_SYSTEM, ICONOGRAPHY_SPEC, VISUALIZATION_ENGINE, MOTION_DESIGN_SPEC written in full.
Added: UX_INFORMATION_ARCHITECTURE, DESIGN_ACCEPTANCE_CHECKLIST, `design/` (interactive UI-only preview, tokens JSON/CSS), `assets/brand/svg` (8 logo variants v0), `assets/icons/svg` (22 icons + active variants); foundation-check guards for legacy name, taglines, design assets and external URLs.
Executed: contrast calculation (2 failing pairs found and fixed), preview stub-DOM smoke test, SVG/JSON validity, foundation check. Not executed: real-browser rendering, performance, accessibility audits, PNG export.

## 2026-12-18 — Owner feedback round
Changed: logo and app icon now come from the owner's image (`assets/brand/logo/`); v0 hand-built SVGs archived; preview rebuilt with a connected interaction layer (spotlight cards, 3D tilt, magnetic buttons, energy ripples, icon stroke traces, interactive charts and a sortable animated table, particle field, view transitions) and a Brand tab; D-19 closed, D-20 superseded; owner authorized all phases.
Added: SECURITY_HARDENING.md, `infra/security/nginx-security.conf`, `.github/workflows/security.yml`, Dependabot config, SECURITY.md.
Executed: stub-DOM smoke test (7,488 renders + pointer/click paths), CSS brace balance, foundation check. Not executed: real browser rendering, security scans, any edge-config test.

## 2026-12-19 — Reference-driven rebuild
Changed: the owner rejected the first interaction layer; it was removed (magnetic buttons, ripples, spotlight borders, tilt, particle field, icon tracing). Rebuilt from the owner's recordings and screenshots: glass surfaces over a drifting aurora, circular page wipe, blur-up stagger, word-by-word headings with an italic accent, rolling digits, morphing glass sidebar with a light bridge and context rail (bottom pill bar on phone), area chart with Months/Weeks morph, tick dial, segmented donut, progress rings, live pulse waveform, animated sortable inventory table. Icon set now 22. MOTION_DESIGN_SPEC §10, ICONOGRAPHY_SPEC §10, VISUALIZATION_ENGINE §5, DESIGN_SYSTEM §5b, UX_INFORMATION_ARCHITECTURE and the acceptance checklist updated.
Executed: stub-DOM smoke test (7,488 renders, interaction paths, chart hover, tween, wipe), CSS brace balance, foundation check. Not executed: real-browser rendering, performance measurement.

## 2026-12-19 (second round) — corrections and research
Changed: Brand tab now shows the owner's chosen App Icon, Logo Circle and Logo Simple; header mark uses Logo Simple; rebuilt icons archived. Fixed numbers: Arabic digits were laid out right-to-left (reversed), currency text split into letters, sales chart (86k) contradicted the sales KPI (1.28M), debts delta shown as bad, waterfall labels truncated ("Reve", "Expe"), donut centre label lost on hover, customers by plan not reconciled with the customer count. Removed distortions (non-uniform sparkline scaling, logo skew, scale squashing, blur on glass). Added tap-away/Escape dismissal for tooltips and chart cursors. Added axes, gridlines and labels to the area chart, heatmap, forecast, Pareto and latency charts. Researched common chart/table patterns and adopted bar list, tracker and the full data-table feature set (UI_PATTERN_RESEARCH.md).
Executed: smoke test with numeric-consistency assertions (7,488 renders), foundation check. Not executed: real-browser rendering.

## 2026-12-20 — Phase 3 start, more screens, Lite mode
Added: Lite mode (manual and auto on low-end devices); preview screens Customers & debts, Finance, owner Plans & subscriptions; `backend/` skeleton (Money, entitlement catalog/engine, host security pipeline, xUnit tests, PostgreSQL core migration with forced RLS, generated plan seed, RLS test script); `scripts/validate_entitlements.py`, `scripts/gen_seed_sql.py`; backend CI workflow; SECURITY-related static guards in the foundation check.
Executed: catalog validation and reference model, preview smoke test with cross-screen assertions, foundation check. Not executed: any compilation or database run.

## 2026-12-21
Fixed (reported by the owner): garbled, italic numbers inside progress rings, dials and donut centres; cards overflowing narrow screens.
Added: preview screens Employees & permissions and owner Security center with a live tamper-evidence demonstration; `AuditChain`, `CredentialGenerator` and tests (C#, not compiled); `scripts/audit_chain_reference.py` with a cross-language vector; audit-chain checks in the foundation script.

## 2026-12-30
- Brand v2 (black/blue/gold/silver) applied to tokens and design preview; old logos archived.
- Startup sequence and press/focus motion added.
- Fixed: open sidebar covered dashboard content (now pushes it at >=900px; starts collapsed below 1100px window). Checked LTR/RTL at 1280 and 1000 in headless Chromium.
- Open: sales-mix donut renders incomplete; category names not translated in Arabic.
