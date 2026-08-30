# Architecture

## Containers
- **SPA** — Angular 22 + Material, MSAL (Entra External ID, OIDC+PKCE). Azure Static Web Apps.
- **API** — ASP.NET Core 10, JWT bearer validation, ApiResult<T>, OpenTelemetry. App Service F1.
- **DB** — Azure SQL (serverless free offer), EF Core 10 migrations, Entra-only auth,
  public network access denied.
- **Databricks (Free Edition, portfolio workspace)** — Unity Catalog Volume for PDFs,
  Job running ai_parse_document + ai_extract, Delta tables bronze/silver/gold, SQL
  Warehouse read via Statement Execution API. Deployed with Asset Bundles.
- **Identity** — Microsoft Entra External ID; users provisioned by admin; app roles
  Owner/Staff/ReadOnly; tenant membership as a custom claim.
- **Telemetry** — Application Insights via OpenTelemetry; correlation ID spans SPA → API
  → Databricks run.

## Solution layout
```
VendorLedger.sln
├─ VendorLedger.Config      options classes + configuration binding only
├─ VendorLedger.Common      cross-cutting helpers/extensions (no business logic)
├─ VendorLedger.Entity      EF entities, enums, DTOs
├─ VendorLedger.Business    logic classes (InvoiceBL, PropertyBL, ContractorBL,
│                           AnalyticsBL) · internal repositories (IRepository<T,TKey>,
│                           BaseRepository) · integrations (IInvoiceExtractor →
│                           DatabricksInvoiceExtractor) · AddBusinessServices()
├─ VendorLedger.WebApi      thin controllers, auth policies, global filters, health
├─ VendorLedger.Tests       xUnit: BL unit tests (faked repos), WebApplicationFactory
│                           integration tests, extraction accuracy harness
├─ vendorledger-web/        Angular workspace
│   └─ src/app/{core,shared,features/{dashboard,properties,contractors,invoices}}
├─ databricks/              Asset Bundle: extraction job notebook + medallion pipeline
├─ infra/                   Bicep (SQL, App Service, SWA, Key Vault, App Insights)
└─ .github/workflows/       ci.yml (build/test/lint/CodeQL/gitleaks), deploy.yml
```

## API surface (v1)
```
POST   /api/v1/invoices                multipart PDF upload → 202 {invoiceId, status:Processing}
GET    /api/v1/invoices?propertyId=&status=&page=
GET    /api/v1/invoices/{id}           includes lines + extraction confidences
PUT    /api/v1/invoices/{id}           edit fields/lines while NeedsReview
POST   /api/v1/invoices/{id}/approve   body {overBudgetOverride?: bool}   [Owner]
POST   /api/v1/invoices/{id}/reject                                       [Owner]
POST   /api/v1/invoices/{id}/mark-paid                                    [Owner]
GET    /api/v1/invoices/{id}/file      PDF stream
GET|POST|PUT|DELETE /api/v1/properties, /api/v1/contractors   (soft delete)
GET    /api/v1/analytics/spend-by-property
GET    /api/v1/analytics/spend-by-contractor?propertyId=
GET    /api/v1/analytics/budget-variance
GET    /healthz (liveness, anonymous) · GET /readyz (deps)
```
All non-health endpoints require auth; write endpoints enforce role policies; every
response is ApiResult<T>; errors are ProblemDetails-shaped inside the envelope.

## Invoice pipeline (async, ADR-0002/0004)
```
SPA drag-drop → POST /invoices → API validates (%PDF, ≤20MB) → Files API PUT to
/Volumes/vendorledger/{tenant}/invoices/{invoiceId}.pdf → Jobs API run-now
(params: invoice_id, tenant_id, path) → BackgroundService polls run state →
on success: Statement Execution API reads silver.invoice_extractions row →
map to Invoice/InvoiceLines + confidences → status NeedsReview → SPA (RxJS polling)
shows PDF beside extracted form → user corrects/confirms → Approve (R1–R6 enforced)
→ AuditEvent → gold tables refresh on schedule → dashboard.
```
Extraction job: read PDF from Volume → text layer check (PyMuPDF) → ai_parse_document
only if no text layer → ai_extract (standard mode) with the invoice schema → write
bronze (raw parse), silver (typed extraction + confidence), tenant-tagged.

## Tenancy (ADR-0003)
TenantId on every business entity; EF global query filter from ITenantContext (claim);
SaveChanges interceptor stamps inserts and throws on cross-tenant writes; files pathed
per tenant; Delta tables carry tenant_id; every warehouse query parameterized by tenant.
Two seeded tenants: real + demo (synthetic data, nightly reseed, auto-login demo user).

## Integration patterns in use
SPA→API: REST/JSON over HTTPS · API→SQL: repository + EF Core · API→Databricks:
application integration over REST (Files, Jobs, Statement Execution; OAuth M2M service
principal; inbound-only per Free Edition) · Databricks internal: batch ELT medallion
(bronze→silver→gold Delta).
