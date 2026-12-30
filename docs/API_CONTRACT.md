# API CONTRACT — VYRON

> Status: SPECIFIED — NOT STARTED · Last updated: 2026-12-17 · Source: Master Prompt §3, §6.5, §18 · Owning phase: 3 (foundation), grows each phase

## Intent
REST (+ SignalR for live events) under a versioned base path; OpenAPI generated from code and checked in CI (contract tests in `tests/contract`).

## Conventions (PROPOSED)
- Auth: bearer access token; tenant and store scope come from the token and server-side membership, **never** from client-supplied IDs alone.
- Every endpoint declares a **feature ID** and a **permission**; undeclared endpoints fail a test.
- Writes accept an `Idempotency-Key`; retries are safe; duplicates return the original result.
- Errors: problem-details format with stable codes; locked-feature code `FEATURE_REQUIRES_HIGHER_PLAN`; no protected data in errors.
- Pagination, filtering and sorting conventions defined with the first list endpoint.

## Contents
Empty until Phase 3. Each endpoint will carry its status label (IMPLEMENTED / TESTED / NOT INTEGRATED).

## First endpoints (2026-12-20, NOT COMPILED)
| Method and path | Access | Feature id |
|---|---|---|
| GET `/healthz` | anonymous | — |
| GET `/api/v0/catalog/summary` | authenticated (authentication not implemented yet) | `reports.basic` |
Rule enforced at startup by `EndpointGuard`: every `/api` endpoint declares `RequiresFeature(id)` or is explicitly anonymous. Rate limits: 300 requests/min per IP globally, 5/min on the `auth` policy.
