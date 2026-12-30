# VYRON — Beyond Business. Beyond Control.

Intelligent business-management and control ecosystem (Android · iOS · Windows · private Owner Control Center · central multi-tenant backend).

> **Honest status (2026-12-17): Phase 1A done, Phase 2 design delivered for owner review.**
> The repository holds specifications, a plan, a structure, design tokens, brand and icon SVGs, and a UI-only interactive
> preview (`design/preview/vyron-design-preview.html`, synthetic data). **No application code exists.** No service has been
> started and no test of application behavior has been run. See `docs/PROJECT_STATUS.md` and `docs/TEST_RESULTS.md`.

## Where to start
| Read this | Why |
|---|---|
| `docs/OPEN_QUESTIONS.md` | Contradictions found in the spec and the decisions the owner must make |
| `docs/IMPLEMENTATION_PLAN.md` | Dependency-aware plan, what can run where |
| `docs/RISK_REGISTER.md` | Risks and mitigations |
| `docs/PROJECT_STATUS.md` | Per-phase and per-feature status |
| `design/preview/vyron-design-preview.html` | Open in a browser: customer and owner screens, icons, charts, motion, tokens |
| `docs/DESIGN_ACCEPTANCE_CHECKLIST.md` | What the owner should review in Phase 2 |
| `docs/PROJECT_MASTER_SPEC.md` | Structured restatement of the master prompt with traceability |

## Repository map
```
docs/            specifications, plans, decisions (source of truth)
design/          UI-only preview and design tokens (not production code)
apps/            customer_app (Flutter), owner_center (web)          — NOT STARTED
backend/         ASP.NET Core modular monolith                        — NOT STARTED
packages/        shared Flutter packages (design system, motion, visualization, hardware) — NOT STARTED
assets/brand/    production brand assets (svg/png/animated)           — NOT STARTED
mock-services/   mock AI provider, mock hardware (dev/test only)       — NOT STARTED
seed-data/       development/test data only, never production          — NOT STARTED
tests/           contract + e2e suites                                 — NOT STARTED
infra/ scripts/  environment tooling; scripts/check_foundation.sh is real and runnable
```

## Only runnable command today
```
make check        # or: bash scripts/check_foundation.sh
```
It verifies required docs, brand-reference checksum, absence of secret files/patterns, `.env.example` placeholders
and the scope guard. It does **not** test product behavior.

## Non-negotiable project rules (from the master prompt)
No invented features · no test reported as passed unless executed · no fake data in production · no secrets in Git ·
no paid service or paid API without the owner's explicit approval · security enforced on the backend · phased delivery.
