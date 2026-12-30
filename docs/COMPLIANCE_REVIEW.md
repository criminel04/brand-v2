# COMPLIANCE REVIEW CHECKLIST — VYRON (Algeria)

> Status: DRAFT checklist for a qualified Algerian tax/accounting professional and lawyer · Last updated: 2026-12-17 · Source: Master Prompt §19, §18
> **VYRON makes no legal, tax or certification claim.** Nothing below has been verified against the official texts by a professional. Legal and fiscal rules must be configurable and versioned in the product.

## 1. Legal references to verify
| Item | State of knowledge |
|---|---|
| Law 25-17 | Web sources indicate it is dated 14 Dec 2025, is the **Finance Law for 2026**, and was published in Official Gazette no. 88 of 31 Dec 2025. The prompt calls it "Finance Law 2025"; naming must be corrected. The articles on cash registers / information systems / retention have **not yet been read or verified** by me. |
| Personal-data protection law (believed to be Law 18-07) | Applicability to VYRON, authority registration/authorization duties, and cross-border transfer rules to be confirmed by counsel. |
| VAT, other taxes, stamp duty on cash payments | Rates and rules must come from official sources at implementation time; never hardcoded without citation. |
| Commercial/accounting record-keeping and retention periods | To be confirmed; drives retention configuration. |

## 2. Questions for the professional
1. Which businesses must use certified/declared cash-register or POS software, and is any certification or declaration required for VYRON itself or for each customer store?
2. Mandatory invoice/receipt content, language, numbering (gap-free? per device? per store?) and cancellation/credit-note rules.
3. Required exports/data access for tax inspection; retention periods and format.
4. Treatment of offline-issued receipts and later synchronization.
5. Tax regimes by customer type (e.g., sole traders vs companies) and how they alter reports.
6. Data hosting location and cross-border processing (cloud outside Algeria; foreign AI providers).
7. Owner/support access to customer data: consent and contract terms; employee-evaluation privacy.
8. Terms of service, privacy notice, and data-processing terms required between owner and customers.

## 3. Product-side hooks (PROPOSED)
Versioned tax/fiscal configuration tables · immutable audit trail · reversal-only corrections · configurable retention/archival · exportable records · feature flags for jurisdiction-specific rules.

## 4. Output expected from the review
A signed-off requirement list that replaces §1's "to verify" entries, plus a record of what was checked, by whom and when.
