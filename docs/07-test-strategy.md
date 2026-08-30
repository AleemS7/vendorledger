# Test Strategy

Pyramid:
1. **Unit (most)** — VendorLedger.Business: rules R1–R6, invoice state machine (every
   legal and illegal transition), tenant interceptor (cross-tenant write throws),
   mappers, extraction result parsing. Repositories faked. Gate: ≥80% lines on Business.
2. **Integration (some)** — WebApplicationFactory with test auth handler: one test per
   controller minimum; upload validation; role policy enforcement (Staff cannot approve).
3. **E2E (few)** — Playwright: login → upload → review → approve → dashboard; demo
   auto-login; role denial path.

**Extraction accuracy harness** — `tests/extraction-harness/`: sample invoice PDFs +
expected JSON per file; scores field-level accuracy; threshold 90% on the real set;
runs on any change to the ai_extract schema or job notebook. Databricks notebook
transforms are pure functions tested with pytest locally.

CI order: build → unit → integration → lint (dotnet format, ng lint) → CodeQL →
gitleaks → coverage gate. E2E runs on demand and before tagging a release.
