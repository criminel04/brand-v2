# OPEN QUESTIONS, CONTRADICTIONS AND DECISIONS — VYRON

> Status: OPEN — revised 2026-12-17 after the owner's review of Phase 1A · Source: Phase 1A review + owner brief of 2026-12-17
> Phone-friendly use: reply with decision IDs, e.g. "D-01 ok, D-03 change to …". ★ = my recommendation. Until answered, ★ defaults are used only as **documented assumptions** (labeled PROPOSED), never as approved scope.

## 0a. Owner delegation (2026-12-18)
The owner approved starting **all phases** and asked not to be asked whether to continue. Consequences: (1) phases proceed in order without per-phase approval gates; (2) my ★ recommendations for D-01…D-18 are adopted as **working decisions**, revisable on request; (3) standing constraints still apply: no paid services or paid APIs, no real AI provider, no payment gateway, no legal or compliance claims without verification, backend-enforced security. Items that only the owner can supply (legal facts, hosting spend, real hardware, store types) stay OPEN and are worked around with documented assumptions.

## 0. Closed by the owner (2026-12-17)
| ID | Closed item | Resolution |
|---|---|---|
| D-00 | Relationship to the earlier DZ BUSINESS OS specification | **CLOSED.** VYRON is the new official name and brand identity of that project; it is the same product, not a separate one. The legacy name is not used in new documentation, configuration, assets or interfaces except in identity-history notes (guarded by `scripts/check_foundation.sh`). Where older material differs, the VYRON master prompt governs (assumption A-09). |
| C-01 | "Reference image contains a dashboard" | **CLOSED.** The image is a brand-identity reference only. No dashboard is expected from it, and no dashboard screenshots, icon examples, chart references or UI mockups will be requested. The complete application experience is designed by me from the written requirements. |
| — | Brand tagline | **CLOSED.** Official tagline: **Beyond Business. Beyond Control.** Other lines visible in the reference image are not approved taglines and are not used. |

## A. Contradictions and gaps (still open)
| ID | Finding | Status |
|---|---|---|
| C-02 | Prompt says "Finance Law 2025, Law 25-17, Official Gazette 88". Web sources indicate Law 25-17 (14 Dec 2025) is the **Finance Law for 2026**, in Gazette 88 of 31 Dec 2025. The cash-register/retention articles themselves are **not verified**. | OPEN — professional review (COMPLIANCE_REVIEW) |
| C-03 | Phase 4 (owner creates accounts) needs an authenticated owner with MFA, listed only in Phase 8. | PROPOSED fix: owner auth + MFA in Phase 3 |
| C-04 | Offline sync is Phase 10, yet Phase 3–5 data models must already be sync-safe. | PROPOSED fix: sync-ready constraints in Phases 3/5 |
| C-05 | "Advanced analytics" in GROW vs "advanced BI / forecasting and advanced analytics" in ELITE; boundary undefined. | OPEN (draft split in PLAN_ENTITLEMENTS) |
| C-06 | Branches/warehouses vs "one store" in START/GROW; hierarchy and gating undefined. | OPEN (D-05) |
| C-07 | Zero-budget, phone-only constraint vs iOS (macOS), Windows builds, hosting, AI providers, real-device tests. | OPEN (COST_REGISTER) |
| C-08 | Owner visibility into customer data and owner AI "review customer activity" vs tenant privacy and data-protection rules. | OPEN (D-07) |
| C-09 | No paid AI without approval vs ELITE needing a configured provider. | RESOLVED by design: Mock provider default; real provider only with explicit approval (D-13) |
| C-10 | No complete feature→plan matrix (offline POS, scale/label printer, variants/serial/batch/expiry, loyalty, attendance, debts, export formats). | OPEN (D-04) |
| C-11 | Owner Control Center technology not specified. | OPEN (D-03) |
| C-12 | Downgrade of multi-store ELITE accounts undefined for the extra stores. | OPEN (D-06) |

## B. Missing information
M-01 hosting target, data-location preference, staging/production budget · M-02 *optional* original vector/high-resolution logo sources, if they exist (design proceeds without them) · M-03 store types at launch · M-04 legal invoice/receipt format and numbering rules · M-05 expected scale (stores, concurrent users, catalog size, offline duration, devices per store) · M-06 real hardware models available for testing · M-07 email/SMS channel for resets and alerts · M-08 backup RPO/RTO and retention · M-09 code license/ownership statement and repository visibility · M-10 terms of service / privacy policy source.

## C. Decisions requested
| ID | Decision | ★ Recommendation |
|---|---|---|
| D-01 | Approve the phase plan with three reorderings (owner auth→3, sync-ready→3/5, hosting by end of 3) | ★ Approve |
| D-02 | START-first vertical slice before GROW/ELITE modules | ★ Approve |
| D-03 | Owner Control Center technology | ★ Flutter Web sharing the design system and charts; revisit if a copy-credentials/accessibility prototype fails |
| D-04 | Plan matrix in PLAN_ENTITLEMENTS (PROPOSED) | ★ Approve with C-05/C-10 rows edited by you |
| D-05 | Hierarchy Customer → Store → Branch → Warehouse; START 1 implicit branch/warehouse; GROW more branches/warehouses in its single store; ELITE more stores | ★ Approve |
| D-06 | ELITE→lower plan: owner picks one active store; others frozen read-only | ★ Approve |
| D-07 | Owner access to customer business data via time-boxed, logged support-access sessions | ★ Approve (subject to legal review) |
| D-08 | Usernames globally unique, normalized, tombstoned after closure | ★ Approve |
| D-09 | Money `numeric(19,4)`, DZD shown with 2 decimals in accounting views, one tested rounding policy | ★ Approve |
| D-10 | Weighted-average costing first, FIFO later | ★ Approve |
| D-11 | Hosting approach decided by end of Phase 3; no spend without approval | ★ Discuss |
| D-12 | Target repository, visibility, branching (trunk-based, protected `main`) | ★ Private repository |
| D-13 | Mock AI provider default; real provider only after explicit approval and caps | ★ Approve |
| D-14 | Typography: IBM Plex Sans + IBM Plex Sans Arabic for UI, Chakra Petch for display only (OFL fonts, bundled, license check pending) | ★ Approve for design review; verify licenses before use |
| D-15 | Tagline shown in English in every locale (brand signature) rather than translated | ★ Approve |
| D-16 | RTL charts: time flows with reading direction (oldest at the end edge), numerals LTR | ★ Approve; validate with Arabic-speaking users |
| D-17 | Number/currency display: Western digits default, "DA" (fr/en) and "د.ج" (ar), locale grouping | ★ Approve |
| D-18 | The Arabic descriptor line in the reference image: not a tagline; use or drop as a product descriptor? | ★ Drop unless you confirm it as approved copy |
| D-19 | Logo | **CLOSED (2026-12-18).** The owner rejected the hand-built v0 logo and ordered the logo and app icon to be taken from the supplied image, rendered as a futuristic animated identity. Done in `assets/brand/logo/`; v0 SVGs archived. Limit: the source image is 1672×941, so the small variants in it are ≈130 px; app icon and circle are rebuilt around the image's high-resolution V |
| D-20 | Phase 2 design acceptance | **Superseded:** the owner reviewed the preview, asked for stronger interactive motion and a new logo (delivered 2026-12-18) and authorized continuing to all phases |

## D. Assumptions in force (documented, revisable)
A-01 time zone Africa/Algiers, storage UTC · A-02 Arabic UI in Modern Standard Arabic · A-03 Western digits by default · A-04 Gregorian calendar · A-05 Flutter's OS floor covers Android 10 / iOS 16 / Windows 10 (verify when installed) · A-06 UUIDv7 identifiers · A-07 backend on current .NET LTS (.NET 10 per the prompt, not verified here) · A-08 PostgreSQL 17 in dev compose · A-09 VYRON master prompt governs over legacy material.
