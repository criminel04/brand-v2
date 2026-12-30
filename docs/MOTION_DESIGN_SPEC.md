# MOTION DESIGN SPEC — VYRON

> Status: PROPOSED — UI ONLY (interaction layer implemented in the preview 2026-12-18; budgets are targets, NOT MEASURED) · Last updated: 2026-12-17 · Source: Master Prompt §12, §4.2 and owner brief of 2026-12-17
> Samples: Motion tab and chart entries in `design/preview/vyron-design-preview.html`. Tokens: `design/tokens/tokens.json` (`motion`).

## 1. Principles
Premium, fluid, precise, purposeful. Motion explains a state change or reveals real data; it never implies activity that does not exist. Three tiers: **critical path** (POS input, payment, scanning) — never animated; **functional** (navigation, controls, dialogs) — ≤ 200 ms; **expressive** (startup, hero, chart entry) — ≤ 900 ms, skippable.

## 2. Tokens
Durations: instant 0 · fast 120 · base 200 · slow 320 · chart 900 · startup 2500 ms. Easings: out `cubic-bezier(.16,1,.3,1)` (entrances, reveals) · in `cubic-bezier(.4,0,1,1)` (exits) · inOut `cubic-bezier(.65,0,.35,1)` (moves). Animate only `transform`, `opacity` and stroke-dash offsets; never layout properties.

## 3. Brand startup and logo reveal
| t (ms) | Event |
|---|---|
| 0–100 | obsidian background, faint ambient violet light at the top edge |
| 100–600 | panther eyes ignite: two almond shapes fade in with glow radius 0→6 px, then hand over to the mark's own eyes |
| 600–1200 | V mark fades in and settles (scale .96→1), left facet lighter, right facet darker |
| 1000–2000 | wordmark strokes draw letter by letter (stroke-dash), the glowing dot in the O lights last |
| 2000–2500 | tagline "Beyond Business. Beyond Control." fades in, then cross-fade to sign-in or the app |
Returning users: 600 ms mark-only fade, or none if the app is already ready. A tap/click skips at any time. The sequence never blocks sign-in, never blocks POS, and is cut short the moment the first screen is ready. Reduced motion: static mark + wordmark for 400 ms.

## 4. Component specifications
| Component | Motion |
|---|---|
| Sidebar / navigation | active marker slides to the new item (200 ms, out); collapse/expand 240 ms width + label fade; phone bottom bar: icon scales 1→1.08 on select |
| Page transitions | 180 ms cross-fade + 8 px shift along the reading direction; no transition for POS |
| Buttons / controls | press scale .97 (120 ms); loading spinner replaces icon; toggles slide 160 ms; checkboxes draw 160 ms |
| Cards / KPI counters | cards enter with 120 ms fade, 30 ms stagger (max 6); KPI counts up 700 ms ease-out and always lands on the exact value; counters on data refresh animate only the delta |
| Tables / filters | rows fade 120 ms on sort; filter chips pop 120 ms; no animation above 200 rows |
| Icons | per ICONOGRAPHY_SPEC §6 |
| Dialogs / drawers | modal scale .98→1 + fade 200 ms; drawer slides from the end edge 240 ms; scrim fade 200 ms |
| Notifications | toast slides 8 px + fade 250 ms, auto-dismiss 3.2 s, pauses on hover/focus; errors do not auto-dismiss |
| Loading | skeleton shimmer 1.2 s loop (static under reduced motion); progress bars determinate when possible |
| Success / warning / error | success mark draws 240 ms; warning: single 2-pulse of the badge; error: 160 ms horizontal nudge on the field, never on the whole page |
| Chart entry | line draws progressively 900 ms; area reveals with the line; bars rise sequentially 40 ms stagger; waterfall builds left to right; heatmap fades by intensity; treemap tiles scale in by size; Sankey bands grow from source; gauges sweep to the measured value; forecast band expands outward from the last actual point |
| Chart data change | morph between datasets 400 ms; highlight changed marks 600 ms; no re-entry animation on live updates |

## 5. AI assistant states (identity: the V mark's eyes as an orb)
| State | Visual |
|---|---|
| Idle | eyes at 40% glow, slow 6 s breathing |
| Listening | eyes widen slightly, input ring in `cy` |
| Processing | facets shimmer once per second |
| Analyzing | thin `cy` scan line crosses the orb, data chips orbit (max 3) |
| Preparing an action | eyes steady, proposal card assembles line by line |
| Awaiting approval | amber ring (`wa`), no motion; clear Approve / Reject controls |
| Executing an approved action | progress ring in `vg`, determinate when possible |
| Completed | ring closes, success mark draws |
| Failed | ring turns `er` with a single nudge; plain-language cause |
| Unavailable | eyes dimmed to 15%, static; text "AI service is currently under maintenance." or a temporary-unavailable message (kept distinct, per AI_SYSTEM_SPEC §5) |

## 6. POS rule
Key presses, scans, quantity changes and Pay produce an instant state change within one frame with no easing. Confirmation uses a non-blocking toast. Nothing waits on an animation to finish.

## 7. Reduced motion, Lite mode, low-end devices
| Mode | Trigger | Behavior |
|---|---|---|
| Full | default | all motion |
| Lite | automatic when the device is low-end (PROPOSED heuristic: ≤ 3 GB RAM, or p95 frame time > 24 ms in the first 2 s) or set by the user | no glow, no blur, no shimmer, no stagger, charts enter with a single fade |
| Reduced | OS "reduce motion" or in-app toggle | no animation beyond ≤ 100 ms opacity changes; counters jump to final value; startup is static; skeletons static |

## 8. Performance budgets (PROPOSED targets — NOT MEASURED)
Frame budget 16.6 ms · ≥ 95% of frames within budget on a mid-range Android during navigation · no animation callback > 4 ms · ≤ 2 glow layers and one blur ≤ 24 px per view · ≤ 12 concurrently animated elements · chart entry ≤ 900 ms · nav-to-idle ≤ 600 ms · startup ≤ 2.5 s and skippable · memory growth from animation caches ≤ 20 MB. Verification plan: Flutter DevTools frame timeline on a low-end Android in Phase 7 and Phase 11.

## 9. Samples in the preview
Startup sequence (replayable) · KPI counter · success/warning/error toasts · skeleton shimmer · button press · line and gauge entries · reduced-motion switch.

## 10. Reference-driven interaction layer v3 (implemented in the preview, 2026-12-19)
Source of direction: the owner's two screen recordings (a glassy morphing sidebar and a glass dashboard with circular page transitions, rolling counters and animated charts) and two screenshots (a space-fleet glass dashboard, a shopping-app redesign). Only ideas and behaviors are reused; no assets are copied. The first interaction layer (magnetic buttons, click ripples, cursor spotlight borders, 3D card tilt, a particle field, icon stroke tracing) was rejected by the owner and **removed**.
One language: spring or `out` easing, blur-up stagger (80 ms steps), soft hover lift, glass surfaces over a slowly drifting aurora. Violet = intent, cyan = data, green/amber/red = status.
| Element | Behavior |
|---|---|
| Page change | a circular wipe grows from the clicked item (≈ 560 ms, obsidian with a violet glow), content swaps under it, the wipe fades while the new page staggers in (blur-up) |
| Headings | words blur-up one by one; the accent word is set in italic serif (non-italic bold in Arabic) |
| Numbers | digits roll like a counter to the exact value (1.2 s, staggered per digit) |
| Cards | glass (blur + translucent fill + light border), lift 3 px on hover |
| Sidebar | a floating glass capsule of round icon buttons; the logo button expands it to a panel with labels (spring width); a light "bridge" slides to the active item and joins a light rail on the panel edge through concave corners; the rail shows context actions that change with the screen; the collapsed capsule shows the active item as a light circle; on phone it becomes a bottom pill bar with a label chip above the active icon |
| Area chart | smooth curve and gradient area draw in, points pop in sequence, hover shows a guide line and a glass bubble that glides with the pointer (value and change), Months/Weeks morph the curve between datasets (800 ms) |
| KPI cards | rolling number, delta chip, sparkline or sequentially growing mini bars |
| Tick dial | 50 ticks light up in sequence to the measured value, number rolls in the center |
| Donut | segments draw one after another, hover a segment or a legend row to dim the rest and read its value in the center |
| Progress rings | arc sweeps to the value, number rolls, sparkline beneath |
| Live pulse | continuous waveform with four vitals that update (owner console); paused when hidden or under Reduced motion |
| Table | rows blur-up in sequence, status dots pulse, stock bars fill, header sort makes rows glide to their new place, filter pills re-run the stagger |
Exclusions and safety: no animation, hover lift or transition inside the POS area; Reduced motion switches everything off (the pulse and aurora freeze); Lite mode (implemented in the preview: header button, automatic on devices reporting ≤ 4 cores or ≤ 3 GB) removes blur, aurora, logo glow animation and the pulse. Status: UI ONLY; performance NOT MEASURED (backdrop blur is the main cost on weak phones); verified by a stub-DOM script test only.

### 10a. Dismissing transient overlays (2026-12-19)
Tooltips, the chart guide line with its bubble, highlighted points and donut dimming are transient. They clear when the user taps or clicks anywhere outside the chart or its legend, presses Escape, or (touch) three seconds after the finger lifts. Entrance animations avoid blur on glass surfaces and use clipping instead of scaling for bars and funnel stages, so shapes are never squashed.
