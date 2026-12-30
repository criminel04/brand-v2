# KNOWN LIMITATIONS — VYRON

> Status: LIVING DOCUMENT · Last updated: 2026-12-17

## Project state
1. No application code exists; the repository is a specification and scaffold (Phase 1A).
2. No service has been started; no test of product behavior has been run.
3. The target GitHub repository was **not inspected** (no network or repository access in the authoring sandbox).
4. No production brand asset exists; the reference PNG is reference-only.

## Environment
5. Authoring sandbox: no network, no .NET, Flutter, Docker or PostgreSQL (see `ENVIRONMENT_REPORT.md`).
6. iOS builds need macOS + Xcode; Windows builds need Windows; neither is available now.
7. No physical hardware available; compatibility cannot be claimed.

## Product and legal
8. No legal, tax or certification claim is made; Algerian requirements are unverified (`COMPLIANCE_REVIEW.md`).
9. Free-tier hosting suitability for production is unverified (R-02).
10. Brand fidelity of code-built vector art relative to the photoreal reference is limited (BRAND_IDENTITY §3).
11. Plan matrix, store/branch hierarchy and downgrade rules are proposals pending approval.

## Phase 2 design (added 2026-12-17)
12. The preview is UI ONLY with synthetic data; only 2 of 15 customer screens and 2 of 13 owner screens are prototyped (others specified in UX_INFORMATION_ARCHITECTURE).
13. The preview was never rendered by me in a real browser; it relies on CSS `light-dark()` and container queries (modern browsers only).
14. Logo SVGs are v0 stylized reconstructions; the photoreal panther is not reproduced; PNG exports do not exist yet.
15. Fonts are proposals; the preview uses system fonts.
16. Nine of the specified chart forms are demonstrated; Sankey, cohort matrix, network graph, dependency map, performance matrix and others are specified only.
17. RTL chart conventions, number formats and Arabic copy need review by Arabic-speaking users.

## 2026-12-18
18. Logo assets are extracted from a 1672×941 raster; large-format use needs a higher-resolution original.
19. The new interaction layer was never run by me in a real browser; feel, frame rate and visual polish are unverified, and it relies on modern CSS (container queries, `light-dark()`, view transitions, `color-mix`).
20. Security: only specification and untested reference configs exist; no scan or test has run.
21. The rebuilt glass interface depends on backdrop blur and an animated aurora; on weak phones it may drop frames until Lite mode exists. The sidebar's light bridge geometry (concave joins, RTL mirroring, phone bar) was never rendered by me.
22. The owner's three logo variants are ≈290 px wide; a 1024×1024 store icon and any print use need a higher-resolution original or an approved redraw.

23. All C# and SQL in `backend/` is uncompiled and unexecuted; expect first-build and first-run fixes (package versions float, `.slnx` format needs a current .NET 10 SDK).
24. The entitlement reference model proves the catalog and algorithm design, not the C# implementation, and cannot cover T-ENT-05/06/07.
25. Authentication, MFA, tenant resolution, audit writing and provisioning are not implemented yet.

26. The fix for garbled centre numbers was verified by code inspection and static checks, not on the reporting device.
27. A hash chain alone cannot detect a full rewrite of the log; external anchoring is still PROPOSED.
