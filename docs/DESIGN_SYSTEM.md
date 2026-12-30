# DESIGN SYSTEM — VYRON

> Status: PROPOSED — UI ONLY (Phase 2 design draft, awaiting owner review) · Last updated: 2026-12-17 · Source: Master Prompt §1, §12, §17, §21 and owner brief of 2026-12-17
> Machine-readable tokens: `design/tokens/tokens.json` and `tokens.css`. Live reference: `design/preview/vyron-design-preview.html`.
> Brand colors are from the master prompt. Everything derived (surface steps, light theme, functional hex values, fonts, scales) is **PROPOSED** until the owner approves this phase.

## 1. Principles
1. Dark-first, premium, precise: the identity is panther/V on obsidian with violet and cyan light; light theme is a full peer, not an afterthought.
2. Glow is a signal, not decoration: only focus, the active navigation marker, primary call-to-action hover, AI state and hero moments may glow (max two glow layers per view). Light theme replaces glow with a hairline shadow.
3. Hierarchy before ornament: surface step, size and weight carry importance; color carries meaning.
4. POS speed first: no animation or blur on any POS input path (see MOTION_DESIGN_SPEC §6).
5. Not a generic admin template: a faceted-V motif (62° facet angle from the mark) is reused for active markers, empty-state art and chart highlights; type and spacing are tuned for Arabic and Latin together.
6. One token set, two shells: the customer app and the owner console share tokens and components but never navigation, routes or bundles (§10).

## 2. Color
### 2.1 Roles and values (dark / light)
| Token | Role | Dark | Light |
|---|---|---|---|
| `bg` | page base | #090B18 (Obsidian Navy) | #F4F2FF (Arctic White) |
| `s1` | raised surface (cards, sidebar) | #171B31 (Deep Graphite) | #FFFFFF |
| `s2` | overlay / selected / inset | #1F2444 | #ECE8FF |
| `tx` | primary text | #F4F2FF | #090B18 |
| `mu` | secondary text | #A7A9C9 | #4B4E6B |
| `bd` | borders, dividers | #2B3158 | #D5CEF2 |
| `vi` | brand violet: fills that carry white text, brand marks | #702BFF | #702BFF |
| `vg` | violet for charts and graphics (3:1 on surfaces) | #8A55FF | #702BFF |
| `ac` | accent ink: links, active label, active icon | #B69CFF (Luminous Lavender) | #5A1FD6 |
| `cy` | information, system, AI-secondary | #18BFFF (Cyber Blue) | #066B8A |
| `ok` / `wa` / `er` | success / warning / critical (hex PROPOSED) | #22C55E / #F59E0B / #FF4D6D | #166534 / #92400E / #C81E4A |

Rules: never use `vi` for body text; status is never color-only (icon + label); at most one accent hue per small component; categorical chart palette limited to 6 hues, sequential scale = `vg`, diverging = `er`↔`ok` with a neutral midpoint.

### 2.2 Surface hierarchy
`bg` (page) → `s1` (card, sidebar, table) → `s2` (selected row, input fill, popover) → overlay scrim `bg` at 72% opacity behind modals and drawers. A surface never sits directly on a surface of the same step without a border.

### 2.3 Contrast (computed in the authoring sandbox with the WCAG 2.x formula; the live preview recomputes them in the browser)
**Dark theme**

| Foreground | Background | Ratio | Text ≥4.5 | UI/large ≥3 |
|---|---|---|---|---|
| tx #F4F2FF | bg #090B18 | 17.70:1 | pass | pass |
| tx #F4F2FF | s1 #171B31 | 15.35:1 | pass | pass |
| tx #F4F2FF | s2 #1F2444 | 13.62:1 | pass | pass |
| mu #A7A9C9 | bg #090B18 | 8.54:1 | pass | pass |
| mu #A7A9C9 | s1 #171B31 | 7.40:1 | pass | pass |
| mu #A7A9C9 | s2 #1F2444 | 6.57:1 | pass | pass |
| ac #B69CFF | bg #090B18 | 8.57:1 | pass | pass |
| ac #B69CFF | s1 #171B31 | 7.42:1 | pass | pass |
| ac #B69CFF | s2 #1F2444 | 6.59:1 | pass | pass |
| cy #18BFFF | bg #090B18 | 9.26:1 | pass | pass |
| cy #18BFFF | s1 #171B31 | 8.03:1 | pass | pass |
| cy #18BFFF | s2 #1F2444 | 7.13:1 | pass | pass |
| ok #22C55E | bg #090B18 | 8.59:1 | pass | pass |
| ok #22C55E | s1 #171B31 | 7.45:1 | pass | pass |
| ok #22C55E | s2 #1F2444 | 6.61:1 | pass | pass |
| wa #F59E0B | bg #090B18 | 9.12:1 | pass | pass |
| wa #F59E0B | s1 #171B31 | 7.90:1 | pass | pass |
| wa #F59E0B | s2 #1F2444 | 7.01:1 | pass | pass |
| er #FF4D6D | bg #090B18 | 6.09:1 | pass | pass |
| er #FF4D6D | s1 #171B31 | 5.28:1 | pass | pass |
| er #FF4D6D | s2 #1F2444 | 4.69:1 | pass | pass |
| white #FFFFFF | vi #702BFF (button fill) | 6.04:1 | pass | pass |
| vg #8A55FF (graphic) | bg #090B18 | 4.50:1 | n/a (graphics only) | pass |
| vg #8A55FF (graphic) | s1 #171B31 | 3.90:1 | n/a (graphics only) | pass |

**Light theme**

| Foreground | Background | Ratio | Text ≥4.5 | UI/large ≥3 |
|---|---|---|---|---|
| tx #090B18 | bg #F4F2FF | 17.70:1 | pass | pass |
| tx #090B18 | s1 #FFFFFF | 19.58:1 | pass | pass |
| tx #090B18 | s2 #ECE8FF | 16.36:1 | pass | pass |
| mu #4B4E6B | bg #F4F2FF | 7.30:1 | pass | pass |
| mu #4B4E6B | s1 #FFFFFF | 8.07:1 | pass | pass |
| mu #4B4E6B | s2 #ECE8FF | 6.75:1 | pass | pass |
| ac #5A1FD6 | bg #F4F2FF | 7.30:1 | pass | pass |
| ac #5A1FD6 | s1 #FFFFFF | 8.07:1 | pass | pass |
| ac #5A1FD6 | s2 #ECE8FF | 6.75:1 | pass | pass |
| cy #066B8A | bg #F4F2FF | 5.46:1 | pass | pass |
| cy #066B8A | s1 #FFFFFF | 6.04:1 | pass | pass |
| cy #066B8A | s2 #ECE8FF | 5.05:1 | pass | pass |
| ok #166534 | bg #F4F2FF | 6.45:1 | pass | pass |
| ok #166534 | s1 #FFFFFF | 7.13:1 | pass | pass |
| ok #166534 | s2 #ECE8FF | 5.96:1 | pass | pass |
| wa #92400E | bg #F4F2FF | 6.41:1 | pass | pass |
| wa #92400E | s1 #FFFFFF | 7.09:1 | pass | pass |
| wa #92400E | s2 #ECE8FF | 5.93:1 | pass | pass |
| er #C81E4A | bg #F4F2FF | 5.08:1 | pass | pass |
| er #C81E4A | s1 #FFFFFF | 5.61:1 | pass | pass |
| er #C81E4A | s2 #ECE8FF | 4.69:1 | pass | pass |
| white #FFFFFF | vi #702BFF (button fill) | 6.04:1 | pass | pass |
| vg #702BFF (graphic) | bg #F4F2FF | 5.46:1 | pass | pass |
| vg #702BFF (graphic) | s1 #FFFFFF | 6.04:1 | pass | pass |

Result: no failing pair in either theme after two corrections made during Phase 2 (a lighter chart violet in dark, a darker cyan in light). Pairs marked "n/a" are graphics, not text. These are calculations, **not** an accessibility audit of rendered screens.

## 3. Typography (PROPOSED — licenses and bundling to be verified before adoption)
| Use | Family | Notes |
|---|---|---|
| UI text, Latin | IBM Plex Sans | OFL; harmonizes with its Arabic sibling |
| UI text, Arabic | IBM Plex Sans Arabic | OFL; +10% line height, no letter-spacing, no italics |
| Display (hero KPIs, section titles, startup only) | Chakra Petch | OFL; angular, echoes the wordmark; Latin only, Arabic falls back to Plex Arabic |
| Numerals / code | IBM Plex Mono or Plex Sans `tnum` | Tabular lining figures in all tables and KPIs |
Fonts are bundled with the apps (no CDN, offline-safe). The Phase 2 preview uses system fonts.

| Step | Size / line (px) | Typical use |
|---|---|---|
| xs | 12 / 16 | captions, chart ticks |
| sm | 13 / 18 | table cells, helper text |
| base | 15 / 22 | body |
| md | 17 / 24 | card titles |
| lg | 20 / 28 | page titles (phone) |
| xl | 24 / 32 | page titles (desktop), KPI |
| 2xl | 32 / 40 | hero KPI |
| display | 44 / 52 | startup, empty-state hero |

### 3.1 Numbers, currency, dates (PROPOSED, see OPEN_QUESTIONS D-17)
Western digits (0–9) by default in all languages (A-03), setting for Arabic-Indic digits · tabular figures · currency shown as **DA** in French/English and **د.ج** in Arabic, amount first, locale grouping (space or comma per locale), no decimals for whole-dinar displays and two decimals in accounting views · negative values use a true minus sign and `er` plus the sign, never color alone · percentages with one decimal at most · dates dd/MM/yyyy, 24-hour time, Gregorian calendar, time zone Africa/Algiers.

## 4. Spacing, grid, density
Base unit 4 px; scale 0, 4, 8, 12, 16, 20, 24, 32, 40, 48, 64.
| Breakpoint | Width | Grid | Margins | Customer shell | Owner shell |
|---|---|---|---|---|---|
| Phone | < 600 | 4 col | 16 | bottom bar (4 primary + More), single column | bottom bar (Overview, Customers, Health, More) |
| Tablet | 600–1023 | 8 col | 24 | collapsible icon rail + content | collapsible rail |
| Desktop | 1024–1439 | 12 col | 32 | 240 px sidebar, content max 1280 | 240 px sidebar |
| Wide | ≥ 1440 | 12 col | 32 | content max 1440, optional right inspector | same |
Touch targets ≥ 44 px; POS actions ≥ 56 px. Density: Comfortable (default) and Compact (tables, POS lists; row 36 px).

## 5. Surfaces, borders, shadows, gradients, glow
Radius: 6 (chips), 10 (controls), 16 (cards), 24 (sheets), pill. Borders 1 px `bd`. Elevation 1–3 are used for popovers, drawers and modals only; cards rely on border plus surface step. Allowed gradients: brand mark and wordmark, primary button hover sheen, hero backgrounds, AI orb. Glow: `0 0 22px rgba(112,43,255,.35)` in dark only. **Lite mode** removes glow, blur and shimmer.

### 5b. Glass language (added 2026-12-19, from the owner's references)
Cards and the sidebar are glass: translucent fill (`--glass`: white 64% in light, Graphite 58% in dark), 1 px light border (`--gb`), backdrop blur 18–22 px, soft violet shadow, over a slowly drifting aurora of violet and cyan blobs (pastel in light theme). Content text keeps the verified token contrast against the surface colors; contrast over the moving aurora is **not** measured. Lite mode removes blur and aurora. Headings pair a bold sans with one italic serif accent word.

## 6. Components (specification; implementation arrives with the Flutter packages)
| Component | Specification |
|---|---|
| Buttons | primary (fill `vi`, white text, 44 px, 56 px in POS), secondary (`s1` + border), ghost, danger (`er`), icon-only (tooltip + label). States: default, hover, focus (2 px `cy` ring), pressed (scale .97, 120 ms), disabled (45%), loading (spinner replaces icon, width locked). One primary per view region |
| Inputs | 44 px, `s2` fill, 1 px border, label above, inline validation text + icon, never placeholder-only labels. Search/scan field always shows scan affordance; barcode wedge input stays focused in POS |
| Cards | stat card (label, value, delta with icon), chart card (title, why-line, chart, text alternative), list card. Radius 16 |
| Tables | sticky header, tabular numerals, right-aligned numbers (end-aligned in RTL), column chooser, row selection, density toggle, empty/loading/error/locked rows; on phone each row becomes a card with the two most important fields |
| Modals / drawers | modal for decisions (≤ 480 px), drawer (end side) for detail/edit, full-screen sheet on phone. Destructive confirmations name the object and require a typed word for irreversible actions |
| Notifications | toast (transient, non-blocking, 3.2 s, severity icon), banner (persistent, page-level), inbox (history). Toasts never carry the only copy of critical information |
| Navigation | sidebar (desktop), rail (tablet), bottom bar ≤ 5 items (phone); active item = `s2` fill + `ac` label + 3 px `vi` marker at the start edge |
| Status patterns | empty (icon, one sentence, one action), loading (skeleton, layout-stable), error (plain cause, retry), locked (lock icon, plan name, no protected data) |

## 7. Themes
Dark and light are fully defined in §2.1 and implemented as token sets (`tokens.css`: light default, dark via `prefers-color-scheme` and `data-theme`). The user can force either. Brand assets have light-background variants.

## 8. Languages, direction, mixed text
- Arabic: RTL; French and English: LTR. Use logical properties only (start/end, never left/right).
- Mirror: layout, navigation, progress, directional icons. Do not mirror: logos, numerals, media controls, checkmarks, object icons.
- Mixed text: wrap every Latin identifier (SKU, IMEI, email, invoice number) in a direction isolate; keep digits LTR; Arabic copy +1 px size and +10% line height; no letter-spacing or italics on Arabic.
- Chart axes in RTL: PROPOSED to follow reading direction for time (oldest at the end edge) — OPEN D-16.
- Tagline: shown in English in every locale as a brand signature (PROPOSED, D-15).

## 9. Responsive behavior (see UX_INFORMATION_ARCHITECTURE for screen layouts)
Layouts are container-driven: content reflows by the width of its container, not the device. Phone: single column, bottom bar, drawers become full sheets, tables become card lists, POS cart becomes a bottom sheet. Desktop: persistent sidebar, multi-column dashboards, tables with column chooser, POS split view.

## 10. Customer app vs Owner console
Shared: tokens, components, icon family, motion. Separate: shells, route trees, navigation, permissions, build targets (PROPOSED as two app targets so owner code never ships in the customer app). Owner console is recognizable at a glance: "OWNER · PRIVATE" ribbon with a cyan top rule, cyan-forward accents, denser tables, and a persistent environment badge (production/staging). No owner link appears anywhere in the customer app.

## 11. Accessibility
Contrast per §2.3 · focus ring on every interactive element · logical keyboard order, full keyboard operation of POS · screen-reader names for icons and chart summaries · text alternative for every chart · reduced motion respected (MOTION_DESIGN_SPEC §7) · text scales to 200% without loss · status never conveyed by color alone.

## 12. What exists and what is verified
Exists: tokens (JSON/CSS), the interactive preview, brand SVG v0, icon SVGs. Executed: contrast calculation; script smoke test of the preview with a stub DOM. **Not done:** rendering in real browsers or devices by me, usability testing, screen-reader testing, font licensing check.
