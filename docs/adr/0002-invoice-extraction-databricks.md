# ADR-0002: Invoice extraction via Databricks ai_parse_document + ai_extract

- Status: Accepted
- Date: 2026-08-30

## Context
Core feature: PDF invoice → structured fields with confidence, human-reviewed before
posting. Employer's EA doc names Azure Databricks as the preferred data/ML platform.
Databricks shipped ai_extract Precision Mode (2026-08-18) for complex documents.

## Options considered
1. Azure AI Document Intelligence prebuilt-invoice — purpose-built, near-real-time, F0 free
   tier; but another Azure service and a weaker differentiation story.
2. Databricks ai_parse_document + ai_extract — aligns with employer platform, integrates
   with the medallion analytics anyway, novel (Aug 2026 feature); batch-style latency.
3. Raw LLM prompting — most control, most failure modes, no layout handling.

## Decision
Databricks path, standard mode (Precision reserved for long/complex docs — wrong tool for
2-page invoices and costlier). .NET orchestrates via Files, Jobs, and Statement Execution
REST APIs (OAuth M2M service principal); async status via polling. Extraction sits behind
IInvoiceExtractor (Strategy) with Document Intelligence documented as the fallback impl.

## Consequences
Stronger platform story and one analytics home; accept minutes-scale extraction latency
(mitigated by async UX) and Free Edition constraints: verify ai_extract availability in
the walking skeleton; portfolio workspace holds synthetic/anonymized data only
(non-commercial terms); production use would move to a paid workspace.
Validated 2026-08-30: ai_extract on Free Edition returned all four fields correctly from invoice text in the SQL editor (~9.5s); numeric fields return as currency strings, normalized in the .NET mapper.
