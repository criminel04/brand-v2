# SECURITY MODEL — VYRON

> Status: DRAFT (Phase 1A) — design intent only, nothing implemented or tested · Last updated: 2026-12-17 · Source: Master Prompt §7, §9.5, §10, §18

## 1. Assets and actors
Assets: customer business and financial data · credentials and sessions · AI provider keys · audit trail · backups · the owner account (which controls everything).
Actors: owner · customer owner (ELITE multi-store) · store/branch employees · AI assistants (never trusted principals) · external attackers · malicious/curious tenants.

## 2. Highest risks
| Threat | Primary controls (PROPOSED) |
|---|---|
| Cross-tenant data access | tenant from token not parameters · EF global filters · PostgreSQL RLS · automated isolation tests |
| Plan/feature bypass | central entitlement engine · per-endpoint feature ID · startup + test check for undeclared endpoints |
| Owner account takeover | MFA (TOTP + recovery codes), step-up re-auth for destructive actions, session management, login alerts, break-glass procedure |
| AI-driven unauthorized action | allowlisted tools · validated args · approval bound to payload hash · proposer ≠ approver · no SQL/shell · prompt-injection treated as hostile input |
| Secret leakage (repo/logs/clients) | no secrets in Git · secret scan in CI · keys server-side only · logging redaction |
| Offline replay/duplication | idempotency keys · server-side dedupe · device registration and revocation |
| Destructive operations (restore, delete) | typed confirmation + MFA step-up + dual confirmation for high-risk + audit |

## 3. Authentication and sessions
- Passwords: modern memory-hard hash (Argon2id preferred; confirm library and parameters in Phase 3). Plaintext is never stored; original passwords are never retrievable.
- Temporary passwords: generated with a CSPRNG, shown once in the owner UI, never logged, forced change after first login.
- Owner: mandatory MFA. Customers/employees: MFA optional first, policy-configurable later.
- Sessions: short-lived access tokens, rotating refresh tokens, server-side revocation, device list.
- Rate limiting and lockout on login and sensitive endpoints (ASP.NET Core built-in rate limiter).

## 4. Authorization layers (all server-side)
1. Account status (Pending/Confirmed/Active/Suspended/Closed). 2. Plan entitlement (feature ID). 3. Role permission. 4. Store/branch scope. 5. Tenant ownership. Deny by default; error responses never include protected data.

## 5. Owner visibility into customer data (decision D-07)
The prompt grants broad owner visibility with logging. PROPOSED stricter model: default view = aggregate/operational metadata; business-data access via a time-boxed **support-access session** with recorded reason, shown in the customer's audit history. Final policy requires owner decision and legal review (Algerian personal-data rules).

## 6. Secrets
Environment/secret store per environment; AI provider keys encrypted at rest (envelope encryption, master key outside the database); never sent to Flutter or browser clients; redacted in logs; rotation procedure in `SECURITY_OPERATIONS.md`.

## 7. Audit
Append-only, DB-enforced (no UPDATE/DELETE grants). Events listed in prompt §18 plus AI proposals/approvals. Includes actor, tenant, action, target, result, timestamp, request id; excludes secrets.

## 8. Data protection
TLS everywhere; encryption at rest where the platform supports it; encrypted backups with periodic restore verification; retention and export/deletion procedures after legal review (`COMPLIANCE_REVIEW.md`).

## 9. Current state
Implemented: none. Tested: none. The only executed check is `scripts/check_foundation.sh` (secret-file/pattern scan of this repository).

> See also SECURITY_HARDENING.md (layered controls, edge config, CI scanners, verification plan).

## 10. Audit chain and credentials (2026-12-21)
**Audit chain:** `hash_i = SHA-256(hash_{i-1} + U+001E + canonical_i)`, canonical = index, time, actor, action, target, result joined by U+001F. It makes edits, deletions and reordering of earlier entries detectable; it does not stop an attacker who can rewrite the whole chain, so the latest hash should also be anchored outside the database (PROPOSED: periodic export to separate storage). The database role already lacks UPDATE/DELETE on the log.
Verified here: Python reference (edit/delete/reorder detected) and the preview's browser implementation produce the same hashes. The C# implementation and its generated vector test are **not compiled**.
**Credentials:** temporary passwords ≥ 12 characters from a 60-character alphabet without look-alikes, all four classes, unbiased CSPRNG sampling; usernames normalized (trim, NFKC, lower case) and unique by database constraint with tombstones. Argon2id hashing is not implemented yet. (The preview's sample password generator is illustrative only and has a small sampling bias.)
