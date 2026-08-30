# ADR-0004: Async extraction — Jobs API + polling BackgroundService, no webhooks

- Status: Accepted
- Date: 2026-08-30

## Context
ai_extract runs as a Databricks job (batch semantics, serverless startup latency).
Free Edition restricts outbound calls from Databricks, so push-style callbacks to the API
are unreliable; the API can always call inbound to Databricks REST endpoints.

## Options considered
1. Webhook from Databricks job to API — blocked/fragile on Free Edition; needs a public callback surface.
2. Polling from a .NET BackgroundService (Channel-based queue; interval + backoff) — simple, inbound-only, testable.
3. Synchronous wait in the request — ties up requests for minutes; unacceptable UX.

## Decision
Option 2. Upload returns immediately with Invoice{status=Processing}; a BackgroundService
polls run state, then reads results via the Statement Execution API and advances the
state machine; the SPA polls invoice status with RxJS (interval + switchMap + takeUntil).

## Consequences
Simple failure model and clean demo UX ("processing…" → review screen); accept polling
latency/cost (bounded, low volume) and one long-lived hosted service to operate.
