# Domain Model

## Ubiquitous language
| Term | Definition |
|---|---|
| Tenant | An isolated company account; all business data is tenant-scoped. |
| Property | A renovation project/site with a budget. |
| Contractor | A vendor/subcontractor with specialty, contact info, and rate notes. |
| Invoice | A billing document from a Contractor against a Property; has a lifecycle. |
| Invoice Line | One charged item on an Invoice, categorized by trade. |
| Extraction | The AI-produced field set from an uploaded PDF, with confidence scores. |
| Approval | The human decision that posts an Invoice to the ledger. |

## Entities
```
Tenant       (Id, Name, Slug, IsActive, CreatedUtc)
AppUser      (Id, TenantId, EntraObjectId, DisplayName, Role[Owner|Staff|ReadOnly], IsActive)
Property     (Id, TenantId, Name, Address, SquareFeet, Budget, TargetStartDate,
              Status[Planned|Active|Complete], CreatedUtc, IsDeleted)
Contractor   (Id, TenantId, Name, Specialty[Electrical|Plumbing|Roofing|Painting|
              Carpentry|Drywall|Flooring|HVAC|Masonry|General], Phone, Email, RateText,
              Location, Notes, IsActive, IsDeleted)
Invoice      (Id, TenantId, PropertyId, ContractorId?, InvoiceNumber, InvoiceDate,
              Subtotal, Tax, Total, Status[Processing|NeedsReview|Approved|Rejected|Paid],
              SourceFilePath, DatabricksRunId?, ExtractionConfidence?, OverBudgetOverride,
              ReviewedBy?, ReviewedUtc?, CreatedUtc, IsDeleted)
InvoiceLine  (Id, InvoiceId, Description, Category[same enum as Specialty], Quantity,
              UnitPrice, Amount)
AuditEvent   (Id, TenantId, EntityType, EntityId, Action, ActorUserId, Utc, PayloadJson)
```
Unique: (TenantId, Slug) on Tenant; (TenantId, ContractorId, InvoiceNumber) on Invoice.
All deletes are soft (IsDeleted) except AuditEvent (append-only, never deleted).

## Invoice state machine (single implementation point: Invoice.TransitionTo)
```
Processing ──extraction ok──▶ NeedsReview ──approve──▶ Approved ──mark paid──▶ Paid
     │                            │    ▲
     └─extraction failed──▶ NeedsReview (manual entry path)
                                  └──reject──▶ Rejected ──re-extract──▶ Processing
```
Illegal transitions throw DomainRuleException. Every transition writes an AuditEvent.

## Business rules (each has unit tests)
- R1: Σ(InvoiceLine.Amount) must equal Subtotal within ±$0.01, else the invoice is
  flagged and cannot be Approved until corrected.
- R2: an Invoice cannot be Approved without a ContractorId.
- R3: an Approval that pushes Σ(approved invoice totals for the Property) above
  Property.Budget requires OverBudgetOverride=true and writes a distinct AuditEvent.
- R4: InvoiceNumber is unique per (Tenant, Contractor).
- R5: only Owner may Approve/Reject/Mark-Paid; Staff may create/upload/edit drafts and
  submit corrections; ReadOnly reads.
- R6: extracted fields with confidence < 0.80 must be human-confirmed before Approve.
