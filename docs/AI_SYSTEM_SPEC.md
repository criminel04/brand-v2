# AI SYSTEM SPEC — VYRON

> Status: SPECIFIED (not started) · Last updated: 2026-12-17 · Source: Master Prompt §10, §12.5 · Owning phase: 9
> No AI provider is configured, and no paid AI API will be enabled without the owner's explicit approval.

## 1. Two separate systems
| | Customer AI Assistant | VYRON INTELLIGENCE (Owner AI) |
|---|---|---|
| Audience | ELITE customers (authorized users) | Owner only, inside Owner Control Center |
| Purpose | Usage help + business analysis (Arabic/French/English) | Platform operations: health, incidents, accounts, security, deployment prep |
| Data scope | Only the caller's authorized tenant/stores | Authorized platform diagnostics and account metadata |
| Action policy | CONFIRM | CONFIRM (+ extra confirmation for high-risk) |
Never share access, prompts, tools or conversation storage between them.

## 2. Data flow (APPROVED)
Read: request → backend authorization → tenant/permission checks → approved data extraction → deterministic calculation → AI interpretation → output validation → response.
Act: request → AI prepares structured proposal → backend validates action and permissions → human approval → backend executes allowlisted operation → audit → verification result.
The model never gets database access, SQL, or arbitrary shell. Financial figures are computed by the accounting engine; the model only explains validated results.

## 3. Action framework (PROPOSED)
- Tool registry: allowlisted tools, typed/validated arguments, declared risk tier, required permission and feature ID.
- Proposal lifecycle: `Proposed → Validated → AwaitingApproval → (SecondConfirmation) → Executing → Verified | Failed | Expired | Rejected`.
- Approval is bound to a hash of the exact payload and expires; changed payload ⇒ new approval. The AI cannot approve its own proposal; proposer ≠ approver. MFA step-up for owner high-risk actions.
- High-risk examples: account/data deletion, restore, auth/security changes, disabling a critical service, deployment, bulk changes, anything that may incur external charges.
- Treat retrieved data and user text as untrusted (prompt injection): it can never add tools or widen permissions.
- Idempotent execution and full audit (proposal, approver, execution, outcome).

## 4. Provider layer (PROPOSED)
Common interface with provider-specific adapters (OpenAI, Anthropic, Gemini, NVIDIA NIM, others) — APIs are not assumed identical. **Default provider: Mock** (deterministic, free) so the whole pipeline and tests run without keys. Owner can add/remove/enable/disable providers, choose model, test connection, set usage and spending caps, set an optional fallback. Keys: encrypted server-side, never in clients or logs. Caps are hard stops. Metrics: requests, tokens, latency, failures, estimated cost.

## 5. Availability messages (§10.6)
No provider configured/enabled → "AI service is currently under maintenance." Provider configured but failing → temporary unavailable message; fallback only if configured. These two states must stay distinguishable.

## 6. UI states (§12.5)
Idle · Listening · Processing · Analyzing · Preparing action · Awaiting approval · Executing · Completed · Failed · Unavailable.

## 7. Forecasting and evaluation
Forecasts show uncertainty and data sufficiency, never certainty. Employee evaluation (ELITE) uses explainable, evidence-backed KPIs; AI may explain but never invents scores or facts.
