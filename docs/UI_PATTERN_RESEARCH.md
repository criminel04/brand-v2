# UI PATTERN RESEARCH — charts and tables

> Status: PROPOSED — research notes and selection for the owner's request of 2026-12-19; licenses and versions must be re-verified at adoption · Last updated: 2026-12-19
> Method: reviewed public comparisons and catalogs of chart and data-table components (React ecosystem, because most dashboard design systems originate there; Flutter packages, because the VYRON apps are Flutter). I took the **patterns** the market converges on and adapted them to VYRON; no third-party code or assets were copied into the preview.

## 1. Sources reviewed
Chart-library comparisons: LogRocket "top 5/8 React chart libraries", wpDataTables React chart guide, AdminLTE React chart libraries, DEV Community "best React chart libraries ranked by performance and use case". Table comparisons: AdminLTE "12 best React data grid and table libraries 2026", Syncfusion data-grid guides, DEV Community "10 most feature-rich React data grids 2026", the TanStack Table repository. Flutter: Flutter Gems "Top Flutter table packages" and the pub.dev licence page of Syncfusion Flutter Charts. Motion/dashboard inspiration: Framer and CodePen-style dashboard galleries plus the owner's own recordings.

## 2. What the market converges on
| Area | Common, well-rated pattern |
|---|---|
| Time series | area chart with light gridlines, y-axis in units, sparse x labels, points on hover, tooltip bubble with value and change, period toggle |
| Composition | donut with a legend list (value + share), hover linking between segment and legend, total in the center |
| Ranking | **bar list**: ranked rows with an inline proportional bar, name and value |
| Status over time | **tracker**: one small block per day, colored by status, hover for detail (uptime) |
| Single KPI | number + delta badge + sparkline or mini bars |
| Load / progress | radial gauge or progress ring with the value in the center |
| Tables | sortable headers, global filter, column visibility, row selection with a bulk-action bar, pagination, sticky header, status badges, inline sparklines |
The most common headless/table base is TanStack Table (MIT, renders no markup; the well-known shadcn/ui data table is a styled recipe on top of it); AG Grid is the common choice for heavy enterprise grids but its advanced features (e.g., row grouping) need a paid Enterprise license.

## 3. What VYRON adopted (preview, UI ONLY) and how it was adapted
| Pattern | VYRON adaptation |
|---|---|
| Area chart with axes | gridlines, "k DA" y-axis with nice round maxima, M1…/W1… x labels, glass bubble that glides, Months/Weeks morph; RTL reverses the time order without mirroring text |
| Donut + legend | segmented draw-in, legend rows with mini bars, hover shows value and share in the center, tap elsewhere resets |
| Bar list | "Top products" on the dashboard and in the catalog; bars fill in sequence |
| Tracker | "API uptime, last 45 days" on the owner overview; one incident and two degraded days with tooltips |
| KPI card | rolling number, delta chip (colour follows meaning: falling debts are good), sparkline or mini bars |
| Radial | 50-tick dial for CPU/memory; progress rings for branch targets |
| Data table | search, filter pills, sortable headers with row glide, checkbox selection with bulk bar, pagination footer, status dots, stock bars, sparklines |
VYRON-specific additions (not typical in generic templates): plan-locked states, DZD formatting, Arabic RTL and mixed Arabic/Latin handling, live platform pulse for the owner, explicit "text alternative" for every chart.

## 4. Production mapping (PROPOSED, decide at Phase 2b/7)
| Need | Option | Notes |
|---|---|---|
| Standard charts in Flutter | `fl_chart` (open source) plus custom painters for the signature forms (tick dial, segmented donut, tracker, Sankey) | popularity and licence of `fl_chart` to be verified when Flutter is available |
| Tables in Flutter | `data_table_2` (sticky headers; about 974 likes on Flutter Gems) or `pluto_grid` (keyboard-driven on desktop/web; about 1.07K likes) | choose after a prototype with Arabic RTL, selection and 10k rows |
| Web Owner Center if not Flutter Web | TanStack Table + a shadcn-style recipe; Recharts or ECharts for charts | MIT, headless |
| **Not adopted** | Syncfusion Flutter charts/datagrid | commercial product; its Community License requires annual revenue under US$1M and fewer than five developers — conflicts with the "no commercial libraries without approval" policy and would break when the company grows |
Licenses and maintenance status must be re-checked on the day a package is added (RISK R-15).
