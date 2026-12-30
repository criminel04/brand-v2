# DEPLOYMENT GUIDE — VYRON

> Status: SPECIFIED — NOT STARTED · Last updated: 2026-12-17 · Source: Master Prompt §3, §9.8, §23 · Owning phase: 12 (with groundwork in 3 and 8)

## Principles
Separate development, staging and production configuration; no real credentials in Git; migrations run by a dedicated job; rollback prepared before each release; a deployment is **successful only after a recorded health check**, not because a deploy file exists.

## Open
Hosting target and budget are undecided (D-11, R-02).

## Contents
Procedures arrive in Phase 12; nothing has been deployed.
