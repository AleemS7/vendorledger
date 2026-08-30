# Requirements

## Functional (stories with acceptance criteria) — mirrored in BACKLOG.md
S1  Sign in via Entra; unauthenticated users see only the login page.
S2  "Try the demo" button signs into the demo tenant as a Staff user without typing credentials.
S3  Staff creates/edits/soft-deletes Properties (name, address, sqft, budget, start, status);
    list shows budget vs approved spend.
S4  Staff creates/edits/soft-deletes Contractors (name, specialty, phone, email, rate, location,
    notes, active); list is filterable by specialty/active.
S5  Staff drag-drops a PDF invoice onto a Property or the Invoices page; sees Processing state
    immediately; non-PDF or >20MB is rejected with a clear message.
S6  When extraction completes, invoice opens in review: PDF left, extracted fields right;
    fields with confidence <0.80 are highlighted; contractor fuzzy-match is suggested,
    never auto-committed.
S7  Staff corrects fields/lines; R1 line-sum check runs live; save keeps NeedsReview.
S8  Owner approves; R2/R3/R5/R6 enforced; over-budget approval requires an explicit
    override confirmation; approved invoices appear in property spend.
S9  Owner rejects with a reason; rejected invoices can be re-extracted or edited manually.
S10 Owner marks Approved invoices Paid.
S11 Any user views an invoice's original PDF.
S12 Dashboard: total spend by property (vs budget), spend by contractor and category,
    donut + table views, current-month incurred.
S13 Every create/update/state change writes an AuditEvent; invoice detail shows history.
S14 Demo tenant reseeds nightly to a known dataset.
S15 Health endpoints report liveness and dependency readiness.

## Non-functional
- Security: all endpoints authenticated; role policies; OWASP ASVS L1; tenant isolation
  unit-proven (cross-tenant write throws).
- Privacy: client vendor data never in repo, logs, or demo tenant.
- Performance: interactive pages <1s p95 warm; extraction async, target <3 min p90.
- Availability: business-hours best effort (free tiers; cold starts accepted).
- Cost: ≤ $5/month.
- Auditability: every invoice state change traceable to actor + timestamp.
- Observability: correlation ID from SPA request through Databricks run ID.
- Data: soft deletes; Azure SQL PITR is the backup story; Volume PDFs are source of truth.

## Data classification
Confidential: contractor contacts, rates, invoice contents/PDFs. Internal: aggregates,
property metadata. Public: none. Confidential data never appears in logs or telemetry.
