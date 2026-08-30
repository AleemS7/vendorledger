# Release Plan

Environments: local dev → cloud demo (demo tenant) → cloud prod (real tenant).
Versioning: SemVer git tags; CHANGELOG.md (Keep a Changelog); GitHub Release per tag;
deploys run from tagged pipeline runs only.

- **v0.1 Walking skeleton** — repo + CI (build/test/lint/CodeQL/gitleaks) + Bicep;
  hello API behind Entra auth; Angular shell with login calling it; one EF entity
  migrated to Azure SQL; Databricks proof: real invoice uploaded to a Volume,
  ai_extract succeeds in SQL editor, then the same round trip via REST from .NET.
- **v0.2 Core domain** — Properties/Contractors CRUD + roles + audit + soft delete;
  tenant filter + interceptor with tests; demo tenant seed + auto-login + nightly reseed.
- **v0.3 Invoice pipeline** — upload → extract → review UI → approve/reject/paid;
  state machine + R1–R6; accuracy harness ≥90%; TDD document in docs/tdd/.
- **v0.4 Analytics** — medallion pipeline via Asset Bundle; gold tables; dashboard
  (spend by property vs budget, by contractor/category); analytics endpoints cached.
- **v1.0 Hardened** — threat model rows closed; runbook complete; E2E green; README
  demo link + video; tag and release.
