# IMPLEMENTATION PLAN — VYRON

> Status: PROPOSED — awaiting owner approval (decision D-01); Phase 1A reviewed by the owner, Phase 2 design delivered for review · Last updated: 2026-12-17 · Source: Master Prompt §25, §28
> Execution environments: **S** authoring sandbox (shell/Python only) · **C** Codespaces/CI Linux (.NET, Docker, Flutter) · **W** Windows · **M** macOS+Xcode · **D** real devices. Only S exists today.

## 0. Authorization (2026-12-18)
The owner approved starting all phases and asked for no further approval gates. The reorderings below and the ★ decisions in OPEN_QUESTIONS are therefore **working decisions**; standing constraints (no paid services/APIs, no real AI provider, no payments, no unverified legal claims) remain. Environment reality: backend and Flutter code can be written in the authoring sandbox but cannot be compiled or tested there; it stays NOT COMPILED / NOT EXECUTED until run in Codespaces or CI.

## 1. Recommended deviations from the prompt's phase order (now working decisions)
1. **Pull owner authentication + MFA into Phase 3.** Phase 4 (owner creates accounts) cannot exist without an authenticated owner; the prompt lists owner MFA only in Phase 8. (C-03)
2. **Make data models sync-ready from Phase 3/5** (UUIDv7 client IDs, device IDs, idempotency keys, append-only stock/finance ledgers, invoice-number ranges). Full sync stays in Phase 10, but retrofitting these later would force rework of Phases 3–5. (C-04)
3. **Decide hosting by the end of Phase 3** (needed for Phases 4, 8, 12 and for any staging verification). (D-11)
4. **Build a START-first vertical slice** (Phases 3 → 4 → 5-START subset → entitlement tests) before GROW/ELITE modules, so something real is usable and verifiable early. (D-02)
5. Phase 2 sample dashboards use clearly labeled **UI ONLY** sample data; no sample figure may appear in a production feature.

## 2. Dependency graph
```
1A Foundation docs ─► 1B Repo live + CI run on GitHub ─► 2 Brand/design ─┐
                                   └────────────────────► 3 Backend/DB (+owner auth/MFA, sync-ready) ─► 4 Owner accounts & plans
                                                                              │                               │
                                                                              └──────────► 5 Customer app (START subset first, then GROW) ◄─┘
                                                                                                  │
                                           6 Multi-store/ELITE ◄──────────────────────────────────┤
                                           7 Analytics/visualization (needs real data from 5/6)   │
                                           8 Owner Control Center (needs 3,4; monitoring needs 7)  │
                                           9 AI (needs deterministic analytics 5/7 + approval UI 8)│
                                           10 Offline & hardware (builds on sync-ready models) ────┘
                                           11 Security/QA/perf ─► 12 Deployment/release
```

## 3. Phases
| Phase | Goal | Key work | Runs in | Exit criteria (all must be evidenced) | Owner approvals |
|---|---|---|---|---|---|
| **1A** (this) | Plan + docs + structure | Spec review, env inspection, risk register, docs, foundation check | S | Docs present; check script executed | Plan approval |
| **1B** | Repo live | Push to GitHub, run CI for real, inspect target repo, confirm no unrelated product code | C | CI run recorded; repo inspection recorded | Repo target, visibility |
| **2** | Brand, design system and UI-only prototypes (**owner review gate**) | Tokens (dark+light), logo v0 SVG set, icon set v0, customer and owner UI-only screens, chart catalog, motion samples, RTL/LTR and responsive examples, accessibility/contrast checks, acceptance checklist | S (delivered), C for Flutter later | See DESIGN_ACCEPTANCE_CHECKLIST; contrast computed; owner approval **required before Phase 3** | Brand fidelity gate (B1), D-14…D-20 |
| **3** | Backend/DB foundation | Identity, **owner auth+MFA**, tenancy, roles/permissions, migrations, API skeleton, audit log, entitlement engine skeleton, sync-ready conventions | C | Integration tests on PostgreSQL pass; tenant-isolation tests (T-TEN) pass | Hosting decision, hashing lib |
| **4** | Owner accounts & plans | Provisioning flow, username uniqueness/tombstones, temp credentials, manual plan assign/upgrade/downgrade/suspend/renew, history | C | **T-ENT-01..12 executed with results recorded** | Plan matrix (D-04) |
| **5** | Customer app | 5a catalog+inventory ledger · 5b POS/sales/payments/returns · 5c customers/debts/suppliers/purchasing · 5d expenses/finance · 5e employees/branches/warehouses · reports | C (+D for scanning) | Workflows persisted via backend; financial/inventory invariants tested | Costing method, rounding |
| **6** | Multi-store/ELITE | One identity, store switcher, consolidated read models, inter-store transfers, performance evaluation | C | Isolation + consolidation tests | Downgrade rule D-06 |
| **7** | Visualization | Semantic chart selector, chart library, custom motion, real-data wiring | C, D (perf) | Chart perf budget met on a low-end Android | — |
| **8** | Owner Control Center | Dashboard, customers/stores, monitoring, DB/backup views, security center, feature mgmt, AI provider UI, maintenance | C | E2E owner flows; destructive-op protections tested | Owner Center tech (D-03) |
| **9** | AI | Provider abstraction, Mock default, encrypted keys, customer assistant, owner AI, tool allowlist, approval workflow, usage/spend caps | C | T-AI suites (authz, approval binding, no-self-approval, caps) pass | **Any real provider: explicit approval** |
| **10** | Offline + hardware | SQLite store, sync queue, conflicts, mock devices, device test docs | C, D | T-SYN suites incl. interrupted sync; physical device matrix documented separately | Device list |
| **11** | Security/QA/perf | Full review, load tests, E2E, recovery drills | C, W, M, D | Documented results; known-limitations updated | Pen-test scope |
| **12** | Release | Deployment, migrations, backup/restore, rollback, user docs | C | Release candidate actually built and tested on suitable environments | iOS/signing/hosting spend |

## 3a. Phase 2 — delivered for review (2026-12-17), and Phase 2b
| Brief item | Where | State |
|---|---|---|
| 1 Tokens + design-system docs | `design/tokens/*`, DESIGN_SYSTEM | UI ONLY / PROPOSED |
| 2 Brand variants + logo proposal | `assets/brand/svg/*` (8 files), BRAND_IDENTITY §4 | v0, fidelity review pending; PNG not produced |
| 3 Customer prototypes | preview: Dashboard, POS, Inventory table, Customers & debts, Finance, locked/empty/loading/error; IA spec for all 15 screens | partial (6 of 15 prototyped) |
| 4 Owner prototypes | preview: Overview, Account provisioning, Plans & subscriptions; IA spec for all 13 | partial (4 of 13 prototyped) |
| 5 Iconography spec + samples | ICONOGRAPHY_SPEC, `assets/icons/svg/*` (22 icons × 2) | v0; POS and hero icons specified only |
| 6 Chart catalog + selection rules | VISUALIZATION_ENGINE; preview Charts tab (9 forms) | 9 demonstrated, rest specified |
| 7 Motion specs + samples | MOTION_DESIGN_SPEC; preview Motion tab | UI ONLY; budgets NOT MEASURED |
| 8 RTL/LTR examples | preview language switch (EN/FR/AR) | UI ONLY |
| 9 Responsive phone/desktop | preview Phone/Desktop frame | UI ONLY |
| 10 Accessibility and contrast | DESIGN_SYSTEM §2.3 (computed), preview Tokens tab | calculation EXECUTED; audits NOT EXECUTED |
| 11 Acceptance checklist | DESIGN_ACCEPTANCE_CHECKLIST | OPEN, awaiting owner |
**Phase 2b (after approval):** prototype the remaining screens, draw POS and hero icons, export PNGs, build Flutter token/component packages, add browser/golden tests. Phase 3 does not start without the owner's explicit approval.

## 4. What can be executed now vs later
- **Now (S):** docs, configs, scripts, spec checks. **Needs C:** every compiled/ DB-backed/ Flutter test. **Needs W:** Windows build. **Needs M:** iOS. **Needs D:** hardware, camera scanning, real-device performance.

## 5. Phase 1B checklist (after your approval)
1. Choose target repo and visibility. 2. Push this scaffold (commands in DEVELOPMENT_GUIDE). 3. Let the foundation workflow run once on GitHub and record the result. 4. Inspect the target repo's existing contents and confirm no unrelated product code. 5. Resolve D-01…D-06 so Phase 2/3 can start.

## 6. Control
After each phase: work completed, files changed, features and status, tests executed + results, known bugs, security concerns, environment limits, remaining tasks, next phase (prompt §26). `PROJECT_STATUS.md` is updated every time.

## Phase 3 progress (2026-12-20)
IN DEVELOPMENT. Done and verified here: entitlement catalog + reference-model tests, generated seed. Written, not compiled: solution, Money, entitlement engine and tests, host security pipeline, PostgreSQL migration with RLS and its test script, backend CI workflow. Next: authentication (Argon2id, JWT, owner MFA), tenant resolution middleware, audit writer, account provisioning API, then compile and run everything in Codespaces/CI.
