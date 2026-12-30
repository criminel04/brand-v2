# VISUALIZATION ENGINE — VYRON

> Status: PROPOSED — design specification; 9 forms demonstrated as UI ONLY with synthetic data, the rest SPECIFIED · Last updated: 2026-12-17 · Source: Master Prompt §11, §12.4, §10.7 and owner brief of 2026-12-17
> Demonstrated in the Charts tab of `design/preview/vyron-design-preview.html`: line + prior period, waterfall, hourly heatmap, treemap, Pareto, funnel, forecast band, gauges, latency distribution. All other forms below are specified only. Chart feature IDs and plan gating are PROPOSED (see PLAN_ENTITLEMENTS).

## 1. Principle and selection
Each business question gets the form that fits its meaning; one template is never reused for convenience. Every chart states its purpose in a "Why this form" line. Charts show real backend data in production; sample figures exist only in labeled previews.

| Question | Form | Do not use |
|---|---|---|
| How did a measure change over time? | line / area / calendar heatmap | pie, 3-D |
| What moved profit or cash? | waterfall / profit bridge | stacked bars |
| Where is stock value or risk concentrated? | treemap / heatmap / aging bars | pie, donut |
| How do items move between stages or places? | Sankey / funnel / flow | network graph |
| How are things connected? | network graph | Sankey |
| What drives most of the result? | Pareto / ranked bars | pie |
| How are values distributed? | histogram / box / percentile markers | average-only tile |
| What might happen next? | forecast band + scenarios | single line without interval |
| How healthy is a system? | gauge + sparkline + threshold bands | decorative animation |
The selector is a tested function: `(questionType, dataShape, volume, locale, permissions) → chartSpec`, with a rationale string shown to the user.

## 2. Common contract (applies to every chart)
- **ChartSpec:** `id`, `family`, `title`, `purpose`, `featureId`, `data` (typed schema below), `units`, `period`, `source` (endpoint + calculation version), `asOf` (timestamp), `locale`, `thresholds?`, `a11y` (summary).
- **Data integrity:** figures come from deterministic backend calculations; the UI never derives financial totals; AI may annotate but never alters values.
- **Labels:** axis titles with units, locale grouping, direct labels preferred over legends when ≤ 4 series; legend at the start edge, clickable to toggle series, keyboard operable; categorical ≤ 6 hues; sequential `vg`; diverging `er`↔`ok`; color is never the only encoding.
- **Interactions:** hover/tap tooltip with exact values and delta; crosshair on time series; legend toggle; brush-zoom on time series ≥ 30 points; drill-through to the underlying table when the user has permission; long-press on phone.
- **States:** loading = skeleton at final size; empty = sentence + cause + action ("No sales in this period"); insufficient data = explicit warning with the threshold (see forecasting); error = cause + retry; locked = plan card, no data.
- **Accessibility alternative:** every chart ships (a) a one-sentence summary (what, range, trend, extremes), (b) a data table behind a "Text alternative" disclosure, (c) a keyboard-reachable focus order across marks, (d) an ARIA label. Sonification is out of scope.
- **Animation:** entry and data-change per MOTION_DESIGN_SPEC §4; disabled in Reduced mode; live updates never replay entry.
- **RTL (PROPOSED, D-16):** time flows with reading direction (oldest at the end edge), legends at the start edge, numerals stay LTR.
- **Performance:** SVG up to ~2,000 marks, canvas above; downsample time series (LTTB) above 2,000 points; chart entry ≤ 900 ms.
- **Export:** PNG, CSV of the displayed data, and PDF embedding (plan-gated per reports.export.* features).

## 3. Families
Columns: form · why · data contract (fields) · interactions and labels · animation.

### 3.1 Sales
| Form | Why | Data contract | Interactions · labels | Animation |
|---|---|---|---|---|
| Line / area + prior period | continuous change and comparison | `[{t, value}]` current + `[{t, value}]` previous, `granularity` | crosshair, delta tooltip, brush, dashed prior series | line draws 900 ms, area follows |
| Comparative bars | compare periods, branches, categories | `[{label, series:[{name,value}]}]` | sorted toggle, direct value labels | bars rise, 40 ms stagger |
| Hourly / daily pattern (heatmap, calendar heatmap) | when demand happens | `[{day, hour, value}]` or `[{date,value}]` | cell tooltip, legend as gradient bar with min/max | cells fade by intensity |
| Period-over-period | magnitude and direction of change | `[{label, current, previous}]` | delta chips with sign + icon | bars grow from the previous marker |
| Peak-hour analysis | staffing and stock timing | `[{hour, avg, p90}]` | band for p90, highlight top 3 hours | band expands |

### 3.2 Financial
| Form | Why | Data contract | Interactions · labels | Animation |
|---|---|---|---|---|
| Waterfall / profit bridge | which factors changed profit | ordered `[{label, delta}]` + start/end totals | click bar → drill to ledger lines; totals distinguished | bars build left to right |
| Cash flow | inflow vs outflow and balance | `[{t, in, out, balance}]` | bars for flows, line for running balance, negative balance flagged | bars rise, line draws |
| Financial breakdown | composition of cost/revenue | `[{label, value, parent?}]` | ranked stacked bar or treemap; % and amount labels | tiles/segments scale in |
| Sankey (money flow) | where revenue goes (COGS, expenses, profit) | `nodes[{id}]`, `links[{source,target,value}]` | hover highlights path; min link width | bands grow from source |
| Margin analysis | which products/categories earn | `[{label, revenue, margin%}]` | scatter with quadrant guides or sorted bars | points fade in |
| Cash reconciliation | expected vs counted cash | `{expected, counted, variance, entries[]}` | variance bar with tolerance band | bar settles |

### 3.3 Inventory
| Form | Why | Data contract | Interactions · labels | Animation |
|---|---|---|---|---|
| Treemap | stock value concentration | `[{category, product?, value}]` | drill into category, area labelled when large enough | tiles scale in by size |
| Stock heatmap | risk by category × warehouse | `[{category, warehouse, coverageDays}]` | threshold legend (critical/low/ok/over) | fade by risk |
| Stock movement flow | transfers and movements | `nodes[{warehouse}]`, `links[{from,to,qty}]` (Sankey) | hover path, filter by period | bands grow |
| Aging | how long stock sits | `[{bucket, value, qty}]` buckets 0–30/31–60/61–90/90+ | stacked or grouped bars, value vs qty toggle | bars rise |
| Reorder analysis | what to reorder now | `[{product, onHand, reorderPoint, max, onOrder}]` | bullet chart; sorted by urgency | marker slides to value |
| Turnover | fast vs slow movers | `[{product, turns, daysOfStock}]` | bars with benchmark line | bars rise |
| Low-stock indicators | immediate attention | `[{product, onHand, reorderPoint}]` | status list with icon + text | none |

### 3.4 Products
| Form | Why | Data contract | Interactions · labels | Animation |
|---|---|---|---|---|
| Pareto | few items drive most revenue | `[{label, value}]` sorted, cumulative computed by backend | 80% reference line, click → product | bars then cumulative line |
| Ranking | top/bottom performers | `[{label, value, rankChange}]` | horizontal bars, rank-change arrow with text | bars rise |
| Lifecycle | where a product is in its life | `[{t, value}]` + `stage` | stage bands (introduction, growth, maturity, decline) labelled as an estimate | curve draws |
| Category comparison | category mix | `[{category, value, share}]` | ranked bars | bars rise |
| Slow-moving analysis | capital tied up | `[{product, daysSinceSale, stockValue}]` | scatter, quadrant for "old + valuable" | points fade in |

### 3.5 Suppliers and purchasing
| Form | Why | Data contract | Interactions · labels | Animation |
|---|---|---|---|---|
| Supplier comparison | choose between suppliers | `[{supplier, price, leadTimeDays, reliability%}]` | dot-plot matrix, same scale per column | dots settle |
| Price history | detect price drift | `[{t, price}]` per supplier | step line, change markers | line draws |
| Delivery performance | on-time reliability | `[{supplier, onTime%, late, avgDelay}]` | bars with target line | bars rise |
| Purchase trends | volume and spend over time | `[{t, spend, qty}]` | dual-axis avoided: two stacked panels | lines draw |
| Purchase flow | order → receipt → payment | stage counts | funnel / flow | stage fills |

### 3.6 Customers
| Form | Why | Data contract | Interactions · labels | Animation |
|---|---|---|---|---|
| Cohort retention matrix | how groups return | `[{cohort, period, retention%}]` | heatmap, diagonal read-out, minimum cohort size shown | fade by value |
| Retention curve | overall return pattern | `[{period, retention%}]` | line with confidence band when n is small | line draws |
| Segmentation | who the customers are | `[{customerId?, recency, frequency, value}]` (aggregated) | RFM treemap or scatter; segment names defined in settings | tiles scale in |
| Purchase frequency | habit | histogram `[{bucket, customers}]` | bin labels, median marker | bars rise |
| Value distribution | concentration of value | `[{decile, share}]` | Lorenz-style curve or decile bars | curve draws |
Customer-level data respects permissions; aggregates hide groups below a minimum size (PROPOSED n ≥ 5).

### 3.7 Employees (ELITE; privacy-sensitive)
| Form | Why | Data contract | Interactions · labels | Animation |
|---|---|---|---|---|
| Performance matrix | several KPIs at once, role-aware | `[{employee, role, hours, kpis:{...}, n}]` normalized by role and hours | small multiples, each KPI with peer median and sample size | marks fade in |
| Comparative indicators | compare to role peers | `[{kpi, value, peerMedian, p25, p75}]` | bullet chart, no rank number | marker slides |
| Activity timeline | what happened when | `[{t, type, ref}]` | zoomable, each event links to evidence | events appear in sequence |
| Sales contribution | share of sales by role | `[{employee, share, hours}]` | bars with hours shown | bars rise |
| Accuracy indicators | returns/corrections rate | `[{employee, rate, count}]` | rate plus absolute count | bars rise |
Rules: no leaderboards, no single composite "score" without visible methodology and evidence, sample sizes always shown, manager review and dispute path present (PLAN: `staff.performance.evaluate`).

### 3.8 Processes and workflows
| Form | Why | Data contract | Interactions · labels | Animation |
|---|---|---|---|---|
| Funnel | stage drop-off | `[{stage, count}]` | % of first and % of previous | stages build top to bottom |
| Flowchart | approval and process logic | `nodes[{id,label,type}]`, `edges[{from,to,label}]` | zoom, node detail | edges draw |
| Sankey workflow | quantity moving between states | as Sankey above | hover path | bands grow |
| Order lifecycle | time across stages | `[{order, stages:[{name,start,end}]}]` | swimlane timeline | segments extend |
| Bottleneck | where time is lost | `[{stage, medianTime, p90}]` | bars + threshold | bars rise |
| Network graph | product–customer or supplier–product links | `nodes`, `links` with weight | cluster highlight, min-weight slider | nodes connect with controlled particle motion (max 40 particles) |

### 3.9 Forecasting
| Form | Why | Data contract | Interactions · labels | Animation |
|---|---|---|---|---|
| Forecast band | future range, not a point | `history[{t,v}]`, `forecast[{t, p10, p50, p90}]`, `method`, `historyLength` | dashed median, shaded band, label "Forecast", interval % in legend | band expands from last actual |
| Scenario comparison | what-if | `scenarios[{name, series}]` | toggle scenarios, assumptions listed | lines draw |
| Seasonal analysis | recurring patterns | `[{period, seasonalIndex}]` | small multiples | marks fade |
| Demand forecast | reorder planning | per product forecast + safety stock | links to reorder analysis | band expands |
| Backtest accuracy | trust calibration | `[{t, forecast, actual}]` | error metric shown | lines draw |
**Data sufficiency (PROPOSED thresholds):** at least 12 periods for a trend forecast and 2 full seasonal cycles for seasonal forecasts; below that the chart shows a warning badge ("Low confidence — 9 of 12 months of history") or is replaced by an explanation. Forecasts are never shown as certain, never without an interval, and always state method and history length.

### 3.10 Owner monitoring
| Form | Why | Data contract | Interactions · labels | Animation |
|---|---|---|---|---|
| Latency distribution | response-time shape | `buckets[{ms, count}]`, `p50,p95,p99` | histogram + percentile markers | bars rise |
| Health gauges | one value vs limits | `{value, warnAt, critAt, unit}` | status text + icon, not color alone | sweep to measured value |
| Dependency map | what depends on what and what is down | `nodes[{id,status}]`, `edges[{from,to}]` | click node → detail, failing path highlighted | status pulses only on change |
| Error timeline | when errors occur | `[{t, count, class}]` | stacked bars, brush, link to logs | bars rise |
| Resource metrics | CPU, memory, storage | `[{t, value}]` | sparklines with threshold line, window selector | live window scrolls |
| Database performance | query and connection health | `[{t, p95ms, connections}]` | two panels, slow-query list | lines draw |
| Event stream | recent platform events | `[{t, severity, text}]` | filter, pause | new rows slide in (≤ 1 per second) |
Monitoring charts show measured values only; no decorative motion; stale data shows an "as of" time and a stale badge.

## 4. Status
Demonstrated (UI ONLY, synthetic): 9 forms listed above. Specified only: everything else. Not executed: chart-selector tests, performance tests, screen-reader tests, RTL axis validation with Arabic-speaking users.

## 5. Forms and interactions demonstrated in the preview (2026-12-19, UI ONLY, synthetic data)
Area chart with points and a Months/Weeks morph · segmented donut with linked legend · tick dial · progress rings with sparklines · live pulse waveform with vitals · KPI sparklines and growing mini bars · animated sortable inventory table with filter pills · waterfall · heatmap · treemap · Pareto · funnel · forecast band · latency distribution. Interactions: hover bubbles and guide line, segment/legend linking, sort glide. Keyboard and screen-reader operation are specified (§2) but not yet implemented in the preview.

## 6. Reference patterns (2026-12-19)
The demonstrated forms follow the patterns the market uses most (area with axes and tooltip, donut with legend, bar list, tracker, KPI with delta, radial, data table with selection and pagination). Selection, adaptations and the production mapping are in `UI_PATTERN_RESEARCH.md`. Number-direction rule: figures are always rendered left-to-right as one isolated run, in Arabic too; currency text stays one run. Delta colour follows meaning, not sign (falling debts are good).
