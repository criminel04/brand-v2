# DEVELOPMENT GUIDE — VYRON

> Status: DRAFT (Phase 1A) — commands below that need Docker/.NET/Flutter are NOT EXECUTED · Last updated: 2026-12-17 · Source: Master Prompt §3, §23

## 1. What works today
```
bash scripts/check_foundation.sh     # real, executed in the authoring sandbox
```
Everything else (backend, apps, database) does not exist yet.

## 2. Putting the scaffold on GitHub (phone-friendly options)
Do not force-push, and inspect the target repository first (it may not be empty).
**Option A — Codespaces in a mobile browser (desktop-site mode):** open the target repo → Code → Codespaces → create. In the VS Code explorer use *Upload…* to add `vyron-foundation-phase1.zip`, then in the terminal:
```
unzip vyron-foundation-phase1.zip -d /tmp/vyron && cp -a /tmp/vyron/vyron/. .
git add . && git commit -m "Phase 1A: foundation docs and structure" && git push
```
**Option B — any machine with git:**
```
unzip vyron-foundation-phase1.zip && cd vyron
git init -b main && git add . && git commit -m "Phase 1A: foundation docs and structure"
git remote add origin <REPO_URL> && git push -u origin main
```
If the remote already has commits: `git fetch origin && git log origin/main --oneline` and review before merging.
Codespaces free-quota limits have not been verified; it is not a permanent server.

## 3. Planned commands (not yet available)
`make db-up` (PostgreSQL via Docker, needs `.env` copied from `.env.example`) · backend build/test/migrate (Phase 3) · Flutter app run/test (Phase 2+) · `make e2e-test` (Phase 11).

## 4. Rules for contributors (human or AI)
- Small, phase-scoped changes; update `PROJECT_STATUS.md` and `CHANGELOG.md` with each change.
- Never commit secrets; `.env` is git-ignored; `.env.example` holds placeholders only.
- Add a dependency only after checking its license and necessity (R-15); prefer free/open-source.
- Every protected endpoint declares a feature ID and permission; every money field is `numeric`.
- A feature is "TESTED" only with a recorded test run; label placeholders (UI ONLY, SIMULATED, NOT INTEGRATED).
- No paid service or paid API without the owner's explicit approval (`COST_REGISTER.md`).

## 5. Coding standards (initial)
`.editorconfig` governs formatting. C#: nullable enabled, warnings as errors, analyzers on. Dart: `flutter_lints`/`very_good_analysis`-style strictness, no hardcoded UI strings (ARB resources), RTL-safe layouts (use start/end, not left/right).

## 6. Backend commands (NOT EXECUTED — need the .NET 10 SDK, available in Codespaces/CI, not in the authoring sandbox)
```
python3 scripts/validate_entitlements.py        # runs anywhere with Python
python3 scripts/gen_seed_sql.py                 # regenerate backend/db/migrations/0002_seed_plans.sql
dotnet build backend/Vyron.slnx
dotnet test backend/Vyron.slnx
psql -v ON_ERROR_STOP=1 -f backend/db/migrations/0001_core.sql   # then 0002, then db/tests/rls_isolation.sql
```
Package versions in the test projects use floating majors and have never been restored; expect first-build fixes.
