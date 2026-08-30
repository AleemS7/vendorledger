# ADR-0003: Single-tenant now, tenant-ready schema forever

- Status: Accepted
- Date: 2026-08-30

## Context
One real client today; possible future customers; a public demo is required for the
portfolio without exposing client data. Full SaaS machinery (signup, billing, tenant
admin) is heavy and raises isolation risk with no current payoff.

## Options considered
1. No tenancy — simplest; demo and client data commingle; painful retrofit.
2. TenantId discriminator + EF global query filter + insert interceptor — ~1 day; enables
   a sealed demo tenant; defers all SaaS machinery.
3. Database-per-tenant — strongest isolation; heavy ops for zero current tenants.

## Decision
Option 2. Tenants are seeded rows (real tenant + demo tenant); users are provisioned in
Entra, no self-signup. TenantId comes only from the server-resolved identity claim, never
client input. Cross-tenant write attempts throw (unit-tested). The demo tenant is the
portfolio mechanism: auto-login demo user, synthetic data, nightly reseed.

## Consequences
Client data sealed from demo visitors; a clean exit ramp to real multi-tenancy; accept the
discipline cost that every query/index is tenant-scoped and filters are never bypassed.
