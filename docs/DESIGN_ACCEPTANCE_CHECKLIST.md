# DESIGN ACCEPTANCE CHECKLIST — VYRON (Phase 2)

> Status: OPEN — nothing below is owner-approved yet · Last updated: 2026-12-17
> Legend: **EXECUTED** = I ran it (evidence given) · **NOT EXECUTED** = not run · **OWNER** = only the owner can judge.

## A. Identity and scope
| # | Item | State |
|---|---|---|
| A1 | VYRON is used everywhere; the previous project name appears only in the three identity-history notes; the guard script enforces it | EXECUTED (foundation check) |
| A2 | Official tagline "Beyond Business. Beyond Control." is the only tagline in the repository; the guard script rejects other taglines | EXECUTED (foundation check) |
| A3 | Reference image treated as brand identity only; no dashboard derived from it | EXECUTED (documented) |
| A4 | No pharmacy, price, payment-gateway or real-AI content in design files | EXECUTED (scope guard + review of preview) |
| A5 | Customer and owner experiences separate; no owner link in customer app | OWNER |

## B. Brand
| # | Item | State |
|---|---|---|
| B1 | Logo and app icon taken from the owner's image (PNG set in `assets/brand/logo/`); v0 SVGs archived | EXECUTED (assets generated and visually inspected by me); OWNER to approve the animated rendering |
| B2 | Transparent PNG exports | EXECUTED (limited by the 1672×941 source) |
| B3 | Animated logo reads as eyes → V → wordmark | OWNER (preview Motion tab) |
| B4 | Fonts licensed and bundled | NOT EXECUTED |

## C. Tokens and accessibility
| # | Item | State |
|---|---|---|
| C1 | Dark and light tokens defined; contrast computed for all text/surface pairs | EXECUTED (0 failing pairs after two fixes) |
| C2 | Contrast recomputed live in the preview Tokens tab | EXECUTED in code path via stub only; OWNER should open the tab |
| C3 | Keyboard operation, focus rings, 44 px targets (56 px POS) | NOT EXECUTED (needs real browsers) |
| C4 | Screen-reader pass | NOT EXECUTED |
| C5 | Status never color-only; every chart has a text alternative | EXECUTED (review of preview markup) |

## D. Screens and layouts
| # | Item | State |
|---|---|---|
| D1 | Customer dashboard, POS, locked states; owner overview, provisioning; empty/loading/error/locked patterns | UI ONLY (preview) |
| D2 | Remaining customer screens (13) and owner screens (11) specified, not prototyped | SPECIFIED |
| D3 | Phone and desktop layouts via container-driven reflow | UI ONLY; OWNER should check on the real phone |
| D4 | Arabic RTL, French and English switch with direction, mixed Arabic/Latin product names | UI ONLY; OWNER (Arabic review) |
| D5 | Plan-lock behavior for START/GROW/ELITE | UI ONLY (presentation; backend enforcement is Phase 3–4) |

## E. Icons, charts, motion
| # | Item | State |
|---|---|---|
| E1 | 22-icon v0 set follows the construction rules | OWNER; legibility at 16 px NOT EXECUTED |
| E2 | Nine chart forms demonstrated with "why this form" lines; all families specified with data contracts | UI ONLY + SPECIFIED |
| E3 | Forecast shows interval and data-sufficiency warning | UI ONLY |
| E4 | Motion samples (startup, counter, toasts, skeleton) and budgets documented | UI ONLY; budgets NOT MEASURED |
| E5 | Reduced-motion switch removes animation | UI ONLY (OS setting and button) |

## F. Verification done by me (and not done)
EXECUTED: syntax check of the preview script; stub-DOM smoke test rendering every tab × language × plan × screen (6,552 renders, no `undefined`/`NaN`) and exercising POS cart/pay and provisioning generate/confirm/activate/reset paths; XML well-formedness of all 48 SVG files; JSON validity of tokens; contrast calculation; foundation check.
NOT EXECUTED: rendering in any real browser or device by me, visual inspection of screenshots, performance measurement, usability testing.

## G. Owner decision
Approve · approve with changes · reject — with the list of changes. Until then, no Phase 3 work starts.

## H. Owner feedback rounds (2026-12-18 and 2026-12-19)
| # | Item | State |
|---|---|---|
| H1 | Brand tab: logo and app icon from the owner's image, animated (parallax, light sweep, breathing eyes) | UI ONLY; OWNER |
| H2 | First interaction layer (magnetic, ripple, spotlight, tilt, particles) | **REJECTED by the owner and removed** |
| H3 | Reference-driven layer v3 (MOTION_DESIGN_SPEC §10): circular wipe, rolling numbers, morphing glass sidebar with light bridge and rail, area/donut/dial/ring/pulse charts, animated table | UI ONLY; OWNER to judge on the real phone |
| H4 | POS excluded from effects; Reduced motion disables all | UI ONLY |
| H5 | Stub-DOM smoke test: 7,488 renders, click paths, chart hover, tween, wipe | EXECUTED (not a browser) |
| H6 | Owner's chosen variants (App Icon, Logo Circle, Logo Simple) used in the Brand tab and header | UI ONLY; OWNER |
| H7 | Review of chart numbers: sales area chart now matches the sales KPI (last month 1,284.5k DA, +8.2%), debts delta coloured as good, waterfall labels fixed, Arabic digits no longer reversed, axes and labels added | EXECUTED (assertions in the smoke test) |
| H8 | Distortions removed: non-uniform sparkline scaling, logo skew, bar/funnel squashing, blur on glass surfaces | EXECUTED in code; visual confirmation by OWNER |
| H9 | Tap-away / Escape dismisses tooltips and chart cursors | UI ONLY; OWNER to try on the phone |
| H11 | Lite mode (manual + automatic) | UI ONLY; performance gain NOT MEASURED |
| H12 | New screens: Customers & debts with payment drawer, Finance, owner Plans & subscriptions with downgrade/upgrade preview | UI ONLY |
| H13 | Fixed garbled ring/dial/donut numbers (owner screenshot) | Code fix; OWNER to confirm on the phone |
| H14 | Employees & permissions, owner Security center with audit-chain verification | UI ONLY |
| H10 | Chart and table patterns chosen from the market (UI_PATTERN_RESEARCH.md): bar list, tracker, data-table feature set | UI ONLY |
