# PROJECT MASTER SPEC — VYRON

> Status: REVISED after owner review of Phase 1A · Last updated: 2026-12-17 · Source: Master Prompt (all sections) + owner brief of 2026-12-17
> This is a structured restatement of the owner's master prompt, with section references (§) for traceability.
> If this file and the owner's original prompt disagree, the original prompt wins and this file must be corrected.
> Items marked **[ASSUMPTION]** are not in the prompt; they are listed in `OPEN_QUESTIONS.md` and need owner approval.

## 1. Purpose
VYRON is a real, secure, maintainable, scalable business-management platform — not a prototype, static dashboard or set of mockups (§0). It combines operations, inventory, sales, financial intelligence, analytics, automation and AI assistance.

**Identity (CONFIRMED by the owner, 2026-12-17):** VYRON is the new official name and brand identity of the project previously called DZ BUSINESS OS — the same product, not a separate one. The legacy name is not used in documentation, configuration, assets or interfaces going forward. Official tagline: **Beyond Business. Beyond Control.** The supplied image is a brand-identity reference only; the complete application experience (customer app and owner console) is designed from the written requirements, and no dashboard, icon, chart or UI references will be requested from the owner.

## 2. Product areas (§2)
| Area | Users | Platforms |
|---|---|---|
| A. VYRON Business | Customers, their employees | Android 10+, iOS 16+, Windows 10/11 |
| B. VYRON Owner Control Center | Platform owner only (private, not a marketing site) | Modern mobile/desktop browsers |
| C. VYRON Central Backend | All of the above via controlled APIs | Cloud, containerized |

No public marketing website in the initial release.

## 3. Approved decisions (not to be changed silently)
| ID | Decision | Source |
|---|---|---|
| AD-01 | Central multi-tenant architecture; strict tenant isolation enforced in backend and DB access layer | §3 |
| AD-02 | Modular monolith first; no microservices without demonstrated need | §3 |
| AD-03 | Stack: Flutter · ASP.NET Core (.NET 10 LTS) · PostgreSQL · SQLite (offline) · REST · SignalR · Docker · GitHub Actions | §3 |
| AD-04 | Redis only when justified by a documented caching/queue/coordination need | §3 |
| AD-05 | Plans START / GROW / ELITE, assigned manually by the owner; no prices anywhere; no checkout, no payment gateway | §6 |
| AD-06 | Plan entitlements enforced by a central backend engine, deny-by-default | §6.5, addendum |
| AD-07 | Two separate AI systems: Customer AI Assistant (ELITE) and private Owner AI "VYRON INTELLIGENCE"; both use policy **CONFIRM** | §10 |
| AD-08 | AI never touches the database directly; deterministic backend calculations for all financial figures | §10.7 |
| AD-09 | Languages: Arabic (full RTL), French, English; currency DZD | §17 |
| AD-10 | Money uses Decimal/Numeric only; posted financial entries corrected only by reversal/adjustment | §4.9 |
| AD-11 | No last-write-wins for financial or inventory data in offline sync | §15 |
| AD-12 | Visual identity: black panther + metallic V, violet/cyan on obsidian; derived from the attached brand reference image (identity only) | §1 |
| AD-13 | VYRON is the new official name of the earlier project (same product); legacy name not used in new artifacts | Owner brief 2026-12-17 |
| AD-14 | Official tagline: Beyond Business. Beyond Control. | §1 + owner brief |
| AD-15 | Visual/UX design is Claude's responsibility, from written requirements; customer app and owner console are separate experiences; Phase 2 ends with an owner review gate | Owner brief |

## 4. Functional scope (module → prompt section)
Dashboard (§4.1) · POS (§4.2) · Products (§4.3) · Inventory (§4.4) · Purchasing & suppliers (§4.5) · Customers & debts (§4.6) · Employees & permissions (§4.7) · Branches & warehouses (§4.8) · Financial management (§4.9) · Reports (§4.10) · Modular feature system (§5) · Plans (§6) · Account provisioning (§7) · Multi-store identity (§8) · Owner Control Center (§9) · AI (§10) · Visualization engine (§11) · Motion engine (§12) · Iconography (§13) · Employee evaluation, ELITE (§14) · Offline sync (§15) · Hardware (§16) · Localization (§17) · Security (§18) · Algerian compliance (§19).
Per-feature plan assignment: see `PLAN_ENTITLEMENTS.md` (draft matrix, needs approval).

## 5. Non-functional requirements
- Security by design; deny-by-default authorization; secrets never in code/logs/clients (§18, §10.8).
- Reproducible environments: dev/staging/prod separated; no real credentials in Git (§3, §23).
- POS responsiveness has priority over any animation (§4.2, §12.6).
- Accessibility: reduced-motion support, readable contrast, keyboard and touch usability (§12.6).
- Auditability: append-only audit trail for sensitive actions (§18).

## 6. Explicit exclusions (§27)
Pharmacy/PHARMA OS functionality · public marketing site · hardcoded prices · customer self-service plan purchase · payment gateway · automatic paid subscriptions · paid AI usage without owner approval · arbitrary AI database access · silent execution of consequential actions · fake analytics in production · unverified compatibility claims.

## 7. Status vocabulary (§26)
Features: NOT STARTED · SPECIFIED · IN DEVELOPMENT · IMPLEMENTED · TESTED · VERIFIED · BLOCKED · DEFERRED.
Qualifiers: **NOT EXECUTED** (test not run) · **UI ONLY** · **NOT INTEGRATED** · **SIMULATED** (mock hardware).
"COMPLETE" is never used because source files exist.

## 8. Working rules (§0)
No invented completed features · no unexecuted test reported as passed · no inert buttons · no fake production data · no exposed secrets · no paid services without approval · no skipped security · placeholders always labeled · no silent requirement changes · no all-at-once generation · phased delivery with acceptance criteria · impossibilities explained with alternatives · missing information documented as assumptions.

## 9. Phases (§25) — see `IMPLEMENTATION_PLAN.md` for the dependency-aware version
1 Foundation · 2 Brand, design system and UI-only prototypes (owner review gate) · 3 Backend & DB foundation · 4 Owner accounts & plans · 5 Customer business app · 6 Multi-store/ELITE · 7 Analytics & visualization · 8 Owner Control Center · 9 AI · 10 Offline & hardware · 11 Security/QA/performance · 12 Deployment & release.
