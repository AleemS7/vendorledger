# VendorLedger — Vision

## Problem
A residential renovation firm managing 13+ concurrent properties coordinates dozens of
subcontractor relationships (electrical, plumbing, roofing, painting, finishing) through
spreadsheets. Vendor pricing, contact records, and invoices are scattered, error-prone,
and slow to answer basic questions: what has each property cost, with whom, against what
budget. Invoice entry is manual and untracked.

## Product in one sentence
A secure multi-tenant web platform where staff manage properties, contractors, and
budgets; drop invoice PDFs to have fields AI-extracted into a review-and-approve
workflow; and see per-property / per-contractor spend analytics.

## Users
- **Owner** — approves invoices, sees all analytics, manages records.
- **Staff** — maintains records, uploads and reviews invoices.
- **ReadOnly** — view-only visibility (role exists in policies; no seeded user in v1).
- **Demo visitor** — auto-login demo-tenant user (Staff rights) for portfolio viewing.

## Success criteria (v1)
1. Invoice from PDF drop to approved ledger entry in under 2 minutes of human time.
2. Owner answers "total spend on a property, by contractor and category, vs budget" in one screen.
3. Field-level extraction accuracy ≥ 90% on the real-invoice test set (accuracy harness).
4. Zero client-identifying data in the repo or demo tenant.

## Non-goals (v1) — new ideas go to BACKLOG.md, not the current milestone
- Payments, AP/accounting integration, vendor self-service portal
- Self-service tenant signup, billing, tenant admin UI
- Mobile apps; offline mode; email/notifications
- Custom per-tenant extraction schemas

## Constraints
- Cost ≤ $5/month on free tiers. Databricks Free Edition is the portfolio workspace and
  holds synthetic/anonymized data only (non-commercial terms); production use would move
  to a paid workspace.
- Stack fixed by ADR-0001. Solo developer using an AI coding agent under CONTRIBUTING.md
  review discipline.
