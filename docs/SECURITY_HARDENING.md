# SECURITY HARDENING — VYRON

> Status: SPECIFIED + reference configs written; **nothing deployed, nothing penetration-tested** · Last updated: 2026-12-18 · Source: owner request "strongly protected against hackers", Master Prompt §10, §18; complements SECURITY_MODEL.md
> Honest framing: no system can be guaranteed unbreakable. The goal is defense in depth, secure defaults, small attack surface, fast detection and tested recovery. Claims below are limited to what exists; everything else is a requirement with a phase and a test.

## 1. Layers and controls
| Layer | Control | Where | State |
|---|---|---|---|
| Edge | TLS 1.2/1.3 only, HSTS (preload-ready), strict CSP (`default-src 'self'`, `frame-ancestors 'none'`, no inline script), `nosniff`, `no-referrer`, COOP/CORP, `no-store` for the owner console | `infra/security/nginx-security.conf` | WRITTEN, NOT TESTED |
| Edge | Per-IP rate limits (login 5/min, API 30/s), connection caps, body size and timeout limits | same | WRITTEN, NOT TESTED |
| Edge | Optional network allowlist / VPN for the owner console, bot and abuse filtering (free options only) | Phase 8 | OPEN |
| App (backend) | Deny-by-default pipeline: authentication → tenant → account status → plan entitlement → role → store scope; parameterized data access only (no string SQL); strict input validation; output encoding; problem-details errors without internals | ARCHITECTURE §5 | SPECIFIED (Phase 3) |
| App | CORS allowlist, no wildcard; cookies `Secure; HttpOnly; SameSite=Strict`; anti-forgery on cookie flows; token audience/issuer pinning; refresh-token rotation with reuse detection | Phase 3 | SPECIFIED |
| App | Rate limiting and lockout with exponential backoff; credential-stuffing signals; generic auth errors (no account enumeration) | Phase 3 | SPECIFIED |
| Identity | Argon2id password hashing; breached-password check (offline list); **owner: mandatory MFA (TOTP + recovery codes, passkeys/WebAuthn preferred)**, step-up re-authentication for destructive actions, short owner sessions, device list and revocation, login alerts | Phases 3 and 8 | SPECIFIED |
| Data | Tenant isolation: tenant from token only, EF filters + PostgreSQL Row-Level Security, cross-tenant tests; encryption at rest; secrets in an external store; AI keys envelope-encrypted; append-only audit log (no UPDATE/DELETE grants) | Phase 3 | SPECIFIED |
| Data | Encrypted backups, off-site copy, restore drills | Phases 11–12 | SPECIFIED |
| Clients | No secrets in apps or web bundle; platform secure storage (Keychain/Keystore) for tokens; optional certificate pinning; release builds obfuscated; web build bundles its own assets (no third-party CDN) | Phases 2b–10 | SPECIFIED |
| AI | Allowlisted tools, payload-bound approvals, no self-approval, no SQL/shell, retrieved text treated as hostile (prompt injection), spend caps | AI_SYSTEM_SPEC | SPECIFIED |
| Supply chain | Lockfiles, pinned CI actions/images, dependency and secret scanning in CI, dependency updates via Dependabot, license policy, SBOM at release | `.github/workflows/security.yml`, `dependabot.yml` | WRITTEN, NOT EXECUTED |
| Operations | Structured logs without secrets, alerting on auth anomalies, incident runbook, key rotation, least-privilege service accounts, separate dev/staging/prod credentials | SECURITY_OPERATIONS | SPECIFIED |

## 2. Threat → control map (top risks)
| Threat | Primary controls |
|---|---|
| Account takeover (customer) | rate limits, lockout, MFA option, breached-password check, session revocation, login alerts |
| Owner takeover | mandatory MFA, step-up, short sessions, optional network allowlist, audit, break-glass runbook |
| Cross-tenant leak (IDOR) | tenant from token, RLS, object-level authorization on every endpoint, isolation tests |
| Plan/feature bypass | central entitlement engine, endpoint declaration test (T-ENT) |
| Injection (SQL/command/template) | parameterized queries, validation, no dynamic SQL or shell, CSP |
| XSS / clickjacking | CSP without inline script, output encoding, `frame-ancestors 'none'` |
| CSRF | SameSite=Strict cookies, anti-forgery tokens, bearer tokens for API clients |
| Brute force / DoS | edge + app rate limits, request limits, timeouts, queue caps |
| Offline replay / tampering | idempotency keys, device registration and revocation, signed sync batches |
| Secret leakage | scanners, no secrets in Git, external secret store, log redaction |
| Malicious dependency | pinned versions, scanning, minimal dependency policy, release SBOM |
| AI abuse | tool allowlist, approvals, caps, no direct DB access |

## 3. Standards used as checklists
OWASP ASVS (target level 2 for the API and owner console), OWASP API Security Top 10, OWASP Top 10, OWASP MASVS for the mobile apps. Mapping tables are produced in Phase 11 with test evidence.

## 4. Verification plan (NOT EXECUTED)
Unit and integration security tests (T-SEC, T-TEN, T-ENT, T-AI) · header check against the deployed edge · OWASP ZAP baseline against staging · dependency/secret/static scans in CI · tenant-isolation fuzzing · restore drill · external penetration test before any real customer data (budget and scope need the owner's approval).

## 5. What exists today
The static design preview has no backend, stores nothing and makes no network calls. Written but untested: edge config, security workflow, Dependabot, `SECURITY.md`. The real protections are built in Phases 3, 8 and 11 and are not claimed until tests run.
