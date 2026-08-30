# VendorLedger

[![ci](https://github.com/AleemS7/vendorledger/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/AleemS7/vendorledger/actions/workflows/ci.yml)

Multi-tenant vendor invoice and spend management with AI-assisted invoice extraction.

Built for a residential renovation firm managing 13+ properties and dozens of
subcontractors: manage properties, contractors, and budgets; drag-and-drop invoice PDFs
for AI field extraction into a human review-and-approve workflow; track per-property and
per-contractor spend against budget.

> **Try it:** _demo link + "Try the demo" auto-login — added at v0.2_
> **2-minute walkthrough video:** _added at v0.3_

## Stack
ASP.NET Core 10 (C# 14) · EF Core 10 · Azure SQL · Angular 22 + Material ·
Microsoft Entra External ID · Databricks (ai_parse_document / ai_extract, Delta medallion,
Asset Bundles) · Bicep · GitHub Actions · OpenTelemetry

## Architecture
Full design in [docs/04-architecture.md](docs/04-architecture.md).

Invoice pipeline: SPA upload → API streams PDF to a Databricks Volume → Jobs API run →
ai_parse_document + ai_extract → results read via Statement Execution API →
review screen (PDF beside extracted fields, low-confidence highlighted) → approve →
ledger + gold analytics.

## Process & design artifacts
- [Vision](docs/01-vision.md) · [Requirements](docs/02-requirements.md) · [Domain model](docs/03-domain-model.md) · [Architecture](docs/04-architecture.md) · [ADRs](docs/adr/) · [Threat model](docs/05-threat-model.md) · [Standards](CONTRIBUTING.md) · [Backlog](BACKLOG.md)
- Conventional Commits · CHANGELOG · SemVer tags · TDDs, runbook, retros in `docs/`

## Run locally
_added with the walking skeleton (v0.1)_

## Status
v0.0 — specs and scaffolding. Release plan in [docs/08-release-plan.md](docs/08-release-plan.md).
