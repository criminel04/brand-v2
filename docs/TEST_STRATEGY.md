# TEST STRATEGY — VYRON

> Status: DRAFT (Phase 1A) · Last updated: 2026-12-17 · Source: Master Prompt §22, §26, addendum

## 1. Rules
A test is "passed" only with a real execution result recorded in `TEST_RESULTS.md`. Otherwise it is **NOT EXECUTED**. Mocks prove interfaces, not hardware. A config file proves nothing about running services.

## 2. Levels and proposed tools (all free/open source; verify licenses before adoption)
| Level | Scope | Proposed tooling |
|---|---|---|
| Unit | money, pricing/discounts, inventory math, entitlements, permissions, provisioning, sync rules, forecast validation | xUnit + plain assertions (note: some popular .NET assertion/mapping/mediator libraries have reportedly moved to commercial licenses — check each) |
| Integration | DB, tenant isolation, API workflows, plan changes, transfers, financial posting, AI adapters, audit | WebApplicationFactory + Testcontainers for PostgreSQL (needs Docker) |
| Security/API | authN/authZ, tenant restrictions, rate limits, validation, secret protection, sessions, unauthorized features | xUnit suites + OWASP ZAP baseline (OSS) |
| Architecture | module boundaries, every endpoint declares feature ID + permission | NetArchTest / reflection tests |
| Flutter | widget, golden (design system, RTL), integration_test | flutter_test, integration_test |
| E2E | customer login, owner login, provisioning, plan assignment, POS, inventory, purchasing, reports, multi-store, AI approval | integration_test / Playwright (Owner Center, depending on D-03) |
| Offline | disconnect, local store, reconnect, retry, duplicates, conflicts, interrupted sync | Dart tests with fake network + backend integration |
| Hardware | mock adapters first; physical device matrix documented separately | mock-services + manual device logs |
| Performance | API latency, DB, concurrency, large catalogs, dashboard/chart rendering, mobile memory | k6 (OSS), Flutter DevTools profiling |
| Disaster recovery | backup, verify, restore, integrity | scripted drill on staging |

## 3. Named suites and IDs
`T-ENT-*` plan entitlements (see PLAN_ENTITLEMENTS.md) · `T-TEN-*` tenant isolation · `T-FIN-*` financial integrity · `T-INV-*` inventory · `T-SYN-*` offline sync · `T-AI-*` AI authorization/approval · `T-SEC-*` security · `T-DR-*` recovery. IDs are allocated when each suite is written.

## 4. Where tests can run
| Environment | Can run |
|---|---|
| Authoring sandbox (this one) | shell/Python only; `scripts/check_foundation.sh` |
| GitHub Codespaces / GitHub Actions (Linux) | .NET, PostgreSQL via Docker, Flutter (Android/Linux/web) — free quota limits to be verified |
| Windows runner/machine | Windows desktop build and tests |
| macOS + Xcode | iOS build and tests (not currently available) |
| Real devices | hardware, camera scanning, performance on weak Android |

## 5. Current state
Executed: `scripts/check_foundation.sh` only (hygiene, not behavior). Everything else: NOT EXECUTED.
