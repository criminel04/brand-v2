# HARDWARE INTEGRATION — VYRON

> Status: SPECIFIED — NOT STARTED · Last updated: 2026-12-17 · Source: Master Prompt §16 · Owning phase: 5 (abstractions), 10 (adapters, device matrix)

## Device classes
Barcode scanners (USB-HID, Bluetooth), QR/camera scanning, receipt printers, label printers, cash drawers, electronic scales.

## Per class (to be specified)
Abstraction · capability detection · connection states · error handling · recovery behavior · compatibility notes.

## Honesty rule
Mock adapters (`mock-services`, `packages/vyron_hardware`) prove interfaces only. A physical-device matrix is filled **only** from real test runs; until then every device is labeled SIMULATED / NOT TESTED and no compatibility is claimed.

## Contents
Empty until Phase 5/10. Real device models available for testing are an open question (M-06).
