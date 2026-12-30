# design/

> Status: UI ONLY — Phase 2 design preview, not production code

- `preview/vyron-design-preview.html` — single self-contained file (no network, no build; logo assets embedded). Tabs: Brand, Customer app (glass morphing sidebar; dashboard, POS, inventory table), Owner console (overview with live pulse, provisioning), States, Icons, Charts, Motion, Tokens. Open it in a browser. Controls: theme, language (EN/FR/AR with RTL), customer plan (START/GROW/ELITE lock behavior), phone/desktop frame, reduced motion. All numbers are synthetic; nothing is saved or sent.
- `tokens/tokens.json` and `tokens/tokens.css` — design tokens (PROPOSED). Regenerate CSS from JSON when tokens change.
- Related assets: `assets/brand/logo/` (logo and app icon from the owner's image), `assets/icons/svg/` (icon set v0). Specs: `docs/DESIGN_SYSTEM.md`, `ICONOGRAPHY_SPEC.md`, `MOTION_DESIGN_SPEC.md`, `VISUALIZATION_ENGINE.md`, `UX_INFORMATION_ARCHITECTURE.md`, `DESIGN_ACCEPTANCE_CHECKLIST.md`.
