# COST REGISTER — VYRON

> Status: IDENTIFIED, NOTHING ACTIVATED OR APPROVED · Last updated: 2026-12-17 · Source: Master Prompt §23, §10.8, §27
> No prices are stated because none were verified. Free-tier limits and card requirements must be checked at decision time (prompt §23) before any service is proposed for adoption.

| Service / item | Needed for | Phase needed by | Cost exposure | Free/OSS route | Approval |
|---|---|---|---|---|---|
| Apple Developer Program | iOS distribution/push/TestFlight | 11–12 | Paid, recurring | None for distribution; simulator only otherwise | NOT APPROVED |
| macOS build machine / macOS CI minutes | iOS builds | 11–12 | Paid or quota-limited | Limited CI quota, to be verified | NOT APPROVED |
| Google Play developer account | Android store distribution | 12 | One-time fee | Side-loaded APK for pilots | NOT APPROVED |
| Windows code-signing certificate | Avoid SmartScreen warnings | 12 | Paid | Unsigned builds (warnings) | NOT APPROVED |
| Production hosting (VM/PaaS) | Backend + Owner Center | 8–12 (decision by 3) | Paid or restrictive free tiers | Free tiers exist; suitability for production unverified | NOT APPROVED |
| Managed PostgreSQL / storage / backups | Persistent data, off-site backups | 3–12 | Paid or limited free tiers | Self-managed PostgreSQL + encrypted off-site copy | NOT APPROVED |
| Domain name + TLS | Owner Center and API | 8 | Domain is paid; TLS via Let's Encrypt is free | Free subdomains from hosts | NOT APPROVED |
| Email/SMS provider | Resets, alerts | 4+ | Paid or quota-limited | Owner delivers temp credentials manually; email on a free tier later | NOT APPROVED |
| AI provider APIs (OpenAI, Anthropic, Gemini, NVIDIA NIM, …) | Real AI | 9 | Usage-based; hard caps required | **Mock provider** default; free/trial tiers only if verified | NOT APPROVED |
| GitHub Codespaces / Actions beyond free quota; private-repo limits | Dev + CI | 1–12 | Quota-limited, then paid | Local devcontainer, public repo, light CI | NOT APPROVED |
| Error-tracking / monitoring SaaS | Operations | 8+ | Free tiers limited | Self-hosted OSS or built-in health pages | NOT APPROVED |
| Commercial libraries (charts, grids, .NET utilities) | UI, backend | 2+ | License fees possible | License policy: OSS/permissive only unless approved | Policy PROPOSED |
| Push notifications | Alerts | 8+ | FCM free; Apple push needs the Apple program | In-app polling/SignalR | NOT APPROVED |

Rule: no row changes to "approved" without the owner's explicit written approval in the conversation.
