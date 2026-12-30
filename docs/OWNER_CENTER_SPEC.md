# OWNER CONTROL CENTER SPEC — VYRON

> Status: SPECIFIED; Overview and Account provisioning screens exist as UI-only prototypes (Phase 2) · Last updated: 2026-12-17 · Source: Master Prompt §7, §9, §10.3–10.5 · Owning phases: 4 (provisioning), 8 (center)

## 1. Nature
Private, cloud-accessible, owner-only web app usable on a phone. Not a marketing site. Separate navigation, access rules and information architecture from the customer app; shared brand tokens only.

## 2. Areas (from §9)
Dashboard · Customers & stores · Account provisioning ("CREATE NEW ACCOUNT") · Plans & subscriptions (manual, no checkout) · Feature management · System monitoring · Database management · Security center · AI provider management + VYRON INTELLIGENCE · Platform updates & maintenance.

## 3. Account provisioning flow (§7, §6.4)
Start → generate unique username → generate strong temporary password → one-time secure display + copy → review → **confirm creation** (state Confirmed) → select plan → **activate** (state Active). Creation and activation are separate audited operations. States: Pending · Confirmed · Active · Suspended · Closed. Usernames unique at DB level with tombstones after closure. Passwords hashed; never retrievable; never logged; forced change after first login.
Ordering dependency: the owner must authenticate (with MFA) before Phase 4 — see OPEN_QUESTIONS C-03.

## 4. Phone-first requirements (PROPOSED)
Single-column responsive layouts · large touch targets · destructive actions need typed confirmation + MFA step-up · copy-to-clipboard for one-time credentials with auto-clear and screen-capture caution · resilient to flaky mobile connectivity.

## 5. Sensitive-access rules
Every owner access to customer business data is logged; support-access sessions proposed (D-07). Destructive operations (restore, deletion, security-config change, bulk changes, deployments) are protected and audited; high-risk ones need an extra confirmation.

## 6. Monitoring truthfulness
Charts and gauges show measured values only; no decorative "activity". A deployment is not "successful" merely because a config file exists — success requires a recorded health check.

## 7. Experience design (Phase 2, PROPOSED)
Full screen-by-screen information architecture, layouts, protections and states: `UX_INFORMATION_ARCHITECTURE.md` §3. Separation rules (owner-only functions never in customer navigation, separate route trees and build targets, "OWNER · PRIVATE" ribbon, environment badge): DESIGN_SYSTEM §10. Technology for the web client remains OPEN (D-03; recommendation Flutter Web). Prototyped in `design/preview`: Owner Overview (KPIs, health gauges, latency distribution, security events) and Account provisioning (stepper, one-time password display, manual plan selection) — UI ONLY, sample values, nothing stored. Not prototyped: the other eleven screens.
