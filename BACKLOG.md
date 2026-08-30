# Backlog

Working agreement: one item = one branch = one PR. Tick items in the same commit that
completes them. New ideas land at the bottom of Later, never in the current milestone.

## v0.1 Walking skeleton
- [x] Scaffold solution + Angular workspace; build green; commit
- [ ] .editorconfig, analyzers, warnings-as-errors; ESLint/Prettier configured
- [ ] CI workflow: build → test → lint → CodeQL → gitleaks; badge in README; branch protection on
- [ ] Manual: Azure free account + Entra External ID tenant; app registrations (SPA + API); document IDs in infra/README
- [ ] Manual: Databricks Free Edition; run ai_extract smoke test on a real invoice in SQL editor; record result in docs/adr/0002 consequences
- [ ] Hello endpoint behind JWT auth; /healthz anonymous; ApiResult<T> + global filters in place
- [ ] Angular shell: MSAL login, authenticated call to hello endpoint, Material layout
- [ ] Bicep: SQL (free offer), App Service F1, SWA, Key Vault, App Insights; deploy workflow
- [ ] Tenant + AppUser entities; first EF migration applied to Azure SQL
- [ ] .NET → Databricks round trip: Files API upload, Jobs API run-now, poll, Statement Execution read
- [ ] Tag v0.1; CHANGELOG entry

## v0.2 Core domain
- [ ] Property entity/repo/BL/controller + tests; soft delete; audit
- [ ] Contractor entity/repo/BL/controller + tests; soft delete; audit
- [ ] Tenant global query filter + SaveChanges interceptor + cross-tenant throw tests
- [ ] Role policies (Owner/Staff/ReadOnly) enforced; integration tests for denials
- [ ] Properties + Contractors Angular features (list/create/edit, Material tables/forms)
- [ ] Demo tenant seeder + demo auto-login button + nightly reseed job
- [ ] Tag v0.2; CHANGELOG

## v0.3 Invoice pipeline
- [ ] Invoice + InvoiceLine entities, state machine with full transition tests
- [ ] Upload endpoint: %PDF magic bytes, 20MB cap, rate limit; Volume write; 202 + Processing
- [ ] Extraction job notebook (text-layer check → ai_parse_document if needed → ai_extract standard mode → silver write); Asset Bundle
- [ ] BackgroundService polling + Statement Execution mapping → NeedsReview
- [ ] Review UI: PDF viewer beside extracted form; <0.80 confidence highlights; contractor fuzzy-match suggestion; RxJS status polling
- [ ] Rules R1–R6 in InvoiceBL + unit tests; approve/reject/mark-paid endpoints
- [ ] Extraction accuracy harness with real + synthetic invoices; ≥90% gate
- [ ] docs/tdd/invoice-pipeline.md
- [ ] Tag v0.3; CHANGELOG

## v0.4 Analytics
- [ ] Medallion pipeline bronze→silver→gold (spend_by_property, spend_by_contractor_category, budget_variance)
- [ ] Analytics endpoints reading gold via Statement Execution; 5-min cache
- [ ] Dashboard feature: totals, donut + table, budget variance, current-month incurred
- [ ] OpenTelemetry wiring end-to-end; correlation ID SPA→API→run ID; App Insights dashboard
- [ ] Tag v0.4; CHANGELOG

## v1.0 Hardened
- [ ] Threat-model rows all Done/Accepted; security headers; CORS strict; rate limits reviewed
- [ ] docs/09-runbook.md (ITIL incident/problem/change; extraction-stuck; SP secret rotation; reseed)
- [ ] Playwright E2E: three happy paths + role denial
- [ ] README: demo link, screenshots/GIF, 2-min video, architecture diagram
- [ ] Tag v1.0; GitHub Release

## Later (not now)
- Vendor self-service portal · payments/AP export · notifications · tenant admin UI ·
  per-tenant extraction schemas · Precision Mode for long documents · Grafana stack swap
