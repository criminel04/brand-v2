# ICONOGRAPHY SPEC — VYRON

> Status: PROPOSED — UI ONLY (v0 set of 22 icons drawn; premium and POS-action icons specified, not drawn) · Last updated: 2026-12-17 · Source: Master Prompt §13 and owner brief of 2026-12-17
> Assets: `assets/icons/svg/<name>.svg` (standard) and `<name>-active.svg`. Visual sheet: Icons tab of `design/preview/vyron-design-preview.html`. Every icon was drawn for VYRON; no third-party icon library is used.

## 1. Construction rules
| Rule | Value |
|---|---|
| Canvas | 24 × 24, live area 20 × 20 (2 px keyline padding) |
| Stroke | 2 px, centered, round caps and round joins (miter only in the logo wordmark) |
| Corner geometry | 2 px radius for small corners, 4 px for container shapes; no sharp internal corners |
| Angles | 0°, 45°, 90° and the brand facet angle (≈ 62°) for premium icons only |
| Optical alignment | circles may reach 20 px, squares 18 px, triangles overshoot 1 px; visual center, not bounding-box center |
| Fill | none in standard state; interior details ≥ 2 px gap from strokes |
| Color | `currentColor`; accent is applied by state, not baked in |
| Complexity | frequent actions ≤ 3 strokes; section icons ≤ 6 strokes; ≥ 2 px minimum detail |

## 2. Sizes
16 (dense tables, chips) · 20 (navigation default) · 24 (default controls) · 32 (cards, POS actions with 56 px target) · 48 and 64 (premium hero only). Below 16 px no icon is used without a text label.

## 3. Variants
| Variant | Treatment |
|---|---|
| Standard | `mu` color, 2 px stroke |
| Hover | `tx` color (desktop only) |
| Pressed | `ac` color, scale .96 for 120 ms |
| Selected / active | `ac` ink + violet 22% tinted fill, on an `s2` rounded plate |
| Status | `ok` / `wa` / `er` / `cy` stroke with a 6 px dot badge; always paired with text |
| Disabled | 45% opacity |
| Animated | per §6; reduced-motion shows the end state |
| Hero (premium) | 48–64 px, gradient stroke `ac`→`vg`, one 22 px glow, optional faceted-V depth layer; used only for major sections, empty-state art and onboarding |
Violet and cyan are used selectively: violet = active/selected/brand; cyan = information, system, AI secondary. An icon never carries both accents at small sizes.

## 4. Arabic RTL and LTR behavior
Icons are mirrored only when their asymmetry encodes direction (arrows, back/forward, send/reply, undo/redo, progress, list indent). Never mirrored: logos, clocks, checkmarks, charts, object icons (box, store, shield, bell, printer), and numerals inside icons. Rotational arrows (sync) keep their rotation direction. Icons that contain text are forbidden. Current set: no icon requires mirroring.

## 5. Icon set v0 (drawn)
Families required by the prompt: sales · inventory · finance · products · customers · suppliers · employees · branches · warehouses · reports · AI · security · system monitoring · settings · notifications · hardware · synchronization. Utility: dashboard, point of sale, lock.

| Name | Family | Files |
|---|---|---|
| `dash` | utility: dashboard | `dash.svg`, `dash-active.svg` |
| `pos` | utility: point of sale | `pos.svg`, `pos-active.svg` |
| `sales` | sales | `sales.svg`, `sales-active.svg` |
| `inv` | inventory | `inv.svg`, `inv-active.svg` |
| `fin` | finance | `fin.svg`, `fin-active.svg` |
| `prod` | products | `prod.svg`, `prod-active.svg` |
| `cust` | customers | `cust.svg`, `cust-active.svg` |
| `sup` | suppliers | `sup.svg`, `sup-active.svg` |
| `emp` | employees | `emp.svg`, `emp-active.svg` |
| `br` | branches | `br.svg`, `br-active.svg` |
| `wh` | warehouses | `wh.svg`, `wh-active.svg` |
| `rep` | reports | `rep.svg`, `rep-active.svg` |
| `ai` | AI | `ai.svg`, `ai-active.svg` |
| `sec` | security | `sec.svg`, `sec-active.svg` |
| `mon` | system monitoring | `mon.svg`, `mon-active.svg` |
| `set` | settings | `set.svg`, `set-active.svg` |
| `bell` | notifications | `bell.svg`, `bell-active.svg` |
| `hw` | hardware | `hw.svg`, `hw-active.svg` |
| `sync` | synchronization | `sync.svg`, `sync-active.svg` |
| `lock` | utility: locked / plan-gated | `lock.svg`, `lock-active.svg` |

## 6. Animated behaviors (specification)
| Icon | Behavior | Duration |
|---|---|---|
| sync | continuous rotation while syncing; one confirming tick when done | 1.2 s loop |
| notifications | single small swing when a new item arrives | 400 ms |
| lock | shackle closes when a feature becomes locked; opens on upgrade | 300 ms |
| AI | sparkle pulses with the AI state (see MOTION_DESIGN_SPEC §5) | per state |
| monitoring | pulse line draws left-to-right in LTR (end-to-start in RTL) only when live data is flowing | 900 ms |
| success / error marks | stroke-draw | 240 ms |
Animated icons never run in POS input paths; all stop under reduced motion.

## 7. POS action icons (SPECIFIED, NOT YET DRAWN)
Simple, fast, heavy-use: scan, search, cart, add, remove, quantity +/−, discount, return, exchange, split payment, cash, card, customer, hold/resume, print receipt, open drawer, void line, numpad. Rules: 32 px at a 56 px target, ≤ 3 strokes, no accent color except the primary Pay action, no animation. They are drawn in Phase 2b after the owner approves the construction rules.

## 8. Premium section icons (SPECIFIED, NOT YET DRAWN)
Analytics, AI Assistant, Security, System health, Inventory, Finance, Owner Overview: hero variants with gradient stroke, layered depth derived from the V facets and a single glow. Used at 48–64 px on dashboards' section headers, empty states and onboarding only.

## 9. Legibility and review checklist (NOT EXECUTED)
Render every icon at 16, 20 and 24 px in both themes · check silhouette distinctness at 16 px · check optical alignment against the grid · verify RTL rules · owner visual approval.

## 10. Implemented behaviors (preview, 2026-12-19)
Icons stay still and legible: hover scales them slightly; the active icon sits on the light "bridge" of the glass sidebar and darkens to obsidian; locked items show a small lock at the end edge. The earlier stroke-tracing and per-icon animations were removed on the owner's feedback. Set size is now 22 icons (plus and share added for context actions). Status: UI ONLY.
