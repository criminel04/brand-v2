# OFFLINE SYNC SPEC — VYRON

> Status: SPECIFIED — NOT STARTED; principles bind Phases 3 and 5 · Last updated: 2026-12-17 · Source: Master Prompt §15, §4.4 · Owning phase: 10

## Preliminary consistency model (PROPOSED)
1. Local SQLite holds products, prices and pending operations for offline POS.
2. The client records **operations** (sale, return, stock adjustment, payment), not row overwrites, each with: client-generated UUIDv7, device ID, store ID, monotonic local sequence, idempotency key, created-at.
3. The server applies operations transactionally, **dedupes by idempotency key**, and returns per-operation results. Retries and interrupted syncs are safe.
4. Conflict classes: (a) financial and inventory — deterministic rules, never last-write-wins; stock is a ledger, so concurrent movements both apply; negative-stock and price-change conflicts follow explicit policy and are surfaced to a user with permission; (b) master data (product name, price list) — versioned with explicit resolution; (c) preferences — last-write-wins is acceptable.
5. Invoice/receipt numbers come from per-device ranges leased from the server (gap/duplicate rules pending legal input M-04).
6. Devices can be registered, revoked and frozen (e.g., frozen stores after a downgrade).
7. Sync status, retry/backoff and recovery are visible to the user.

## Must-pass scenarios (to become T-SYN tests)
disconnect → local sale → reconnect · duplicate upload · interrupted upload resumes · two devices sell the last unit · price changed while offline · revoked device · clock skew · app killed mid-sync.

## Contents
Full protocol, schema and tests arrive in Phase 10 (constraints enforced earlier).
