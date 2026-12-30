# RISK REGISTER — VYRON

> Status: DRAFT (Phase 1A) · Last updated: 2026-12-17 · L = likelihood, I = impact (L/M/H/C = low/medium/high/critical)

| ID | Risk | L | I | Mitigation | Status |
|---|---|:-:|:-:|---|---|
| R-01 | Scope far exceeds a phone-only, no-budget, AI-assisted effort | H | H | Vertical slices, START-first MVP, explicit deferrals, phase gates | Open |
| R-02 | Free-tier production hosting unsuitable for real customer financial data (sleep/limits, no SLA, weak backups) | H | H | Decide hosting early (D-11); self-managed Postgres + encrypted off-site backups; staging≠prod; honest go-live criteria | Open |
| R-03 | iOS and Windows builds/signing/store accounts need macOS/Windows and paid accounts | C | M | Android + Windows-via-CI first; iOS deferred until approved spend or access | Open |
| R-04 | Hardware compatibility cannot be proven without physical devices | H | M | Mock adapters + a device test matrix filled only from real runs; no compatibility claims | Open |
| R-05 | Panther/V vector fidelity below the reference | H | M | Stylized faithful reconstruction + owner fidelity gate; request original sources | Open |
| R-06 | Cross-tenant data leak | L | C | Tenant from token, EF filters, PostgreSQL RLS, T-TEN suite, code review checklist | Open |
| R-07 | Plan-entitlement bypass | M | H | Central engine, deny-by-default, T-ENT suite, endpoint declaration meta-test | Open |
| R-08 | Offline conflicts corrupt stock/finance | M | C | Operation-based sync, append-only ledgers, deterministic rules, T-SYN suite | Open |
| R-09 | Invoice-number gaps/duplicates from offline devices | M | H | Per-device ranges, legal confirmation (M-04) | Open |
| R-10 | Algerian fiscal/data-protection non-compliance | M | C | No compliance claims; professional review (COMPLIANCE_REVIEW); configurable versioned rules | Open |
| R-11 | Owner account compromise = total compromise | M | C | Mandatory MFA, step-up auth, session controls, audit, break-glass runbook | Open |
| R-12 | Owner AI prompt-injection or unauthorized action | M | C | Allowlisted tools, payload-bound approvals, no self-approval, no SQL/shell, untrusted-data handling | Open |
| R-13 | Customer AI leaks another tenant's data | L | C | Retrieval only after backend tenant checks; no cross-tenant context; T-AI suite | Open |
| R-14 | AI cost overrun | M | H | Mock default, hard caps, explicit approval before any paid provider | Open |
| R-15 | Dependency license drift (libraries turning commercial) | M | M | License policy, review before adding packages, lockfiles | Open |
| R-16 | Heavy motion/charts hurt weak Android and POS speed | H | M | Performance budgets, reduced-motion, lite mode, POS never animation-blocked | Open |
| R-17 | Flutter Web limitations for the Owner Center (text selection, accessibility, size) | M | M | ADR on D-03; prototype copy-credentials and a11y early | Open |
| R-18 | Backups never restore-tested | M | C | Scripted restore drills on staging, recorded results | Open |
| R-19 | Secrets leak through repo/CI/logs | M | H | .gitignore, secret scan in CI, log redaction, rotation runbook | Mitigation partly in place (scan runs locally) |
| R-20 | Codespaces quota exhaustion/ephemerality blocks work | H | M | Portable devcontainer, commit often, alternate environment documented | Open |
| R-21 | Plan-matrix ambiguity causes rework | H | M | Approve PLAN_ENTITLEMENTS matrix before Phase 4 | Open |
| R-22 | Arabic RTL / mixed-script defects | M | M | RTL golden tests, mixed-text review, native-speaker review | Open |
| R-23 | Conflicts between older material and the VYRON master prompt | M | M | Owner confirmed VYRON is the new official name of the earlier project; the VYRON master prompt governs (A-09); legacy name guarded by the foundation check | **Closed** 2026-12-17 |
| R-24 | Owner access to customer data creates legal/trust exposure | M | H | Support-access sessions, logging, contract terms (D-07) | Open |
| R-25 | Context loss between working sessions | H | M | Docs as source of truth; PROJECT_STATUS updated every session | Open |
| R-26 | Preview and designs not verified in real browsers/devices by me; runtime defects possible | H | M | Owner opens the preview on the real phone; checklist C3/D3; automated browser tests in Phase 2b/11 | Open |
| R-27 | Designing the whole UX from text only (no owner references) may miss real shop-floor needs | M | H | Owner review gate; POS flows reviewed with a real cashier before Phase 5; keep POS layouts simple | Open |
| R-28 | Font licensing/bundling unverified (D-14) | M | M | Verify OFL terms, bundle locally, fall back to system fonts | Open |
| R-29 | RTL chart conventions (time axis direction) may not match user expectations | M | M | D-16; validate with Arabic-speaking users before Phase 7 | Open |
| R-30 | CSS `light-dark()` and container queries need modern browsers/WebViews | M | M | Provide token fallbacks in `tokens.css`; define minimum browser versions in Phase 8 | Open |
| R-31 | Logo v0 may fall short of the reference's panther fidelity | H | M | Fidelity gate B1, decision D-19, original sources if required | Open |
| R-32 | Glow, blur and animation can overload low-end Android | H | M | Lite mode, budgets in MOTION_DESIGN_SPEC §8, device test in Phase 7/11 | Open |
