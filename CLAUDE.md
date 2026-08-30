# CLAUDE.md — VendorLedger agent instructions

VendorLedger: multi-tenant vendor invoice and spend management platform.
Stack: ASP.NET Core 10 / C# 14 API · EF Core 10 · Azure SQL · Angular 22 + Material SPA ·
Microsoft Entra External ID · Databricks (ai_parse_document/ai_extract, Delta medallion,
Asset Bundles) · Bicep · GitHub Actions.

Context files, in priority order: docs/01-vision.md, docs/03-domain-model.md,
docs/04-architecture.md, docs/02-requirements.md, docs/adr/*, CONTRIBUTING.md,
docs/08-release-plan.md, BACKLOG.md.

## Non-negotiable rules
1. **Plan before code.** For any multi-file task, list the files you'll create/modify and
   the approach; wait for approval before implementing.
2. **Layering:** controllers are thin pass-throughs. ALL business logic lives in
   VendorLedger.Business logic classes (InvoiceBL, PropertyBL, ContractorBL, …).
   Repositories only do data access, are `internal`, implement the generic
   `IRepository<TModel,TKey>`, extend `BaseRepository`, and are registered via
   `AddBusinessServices()`. Never put logic in repositories or controllers.
3. **Every business rule ships with xUnit tests in the same task.** Repositories are
   faked in unit tests. The invoice state machine has a test per legal AND illegal
   transition.
4. **Responses use the `ApiResult<T>` envelope**; errors flow through the global
   exception handler. No try/catch-and-swallow.
5. **Tenant safety:** every tenant-scoped entity carries TenantId; the EF global tenant
   query filter is never bypassed (`IgnoreQueryFilters` is forbidden without an ADR);
   TenantId is resolved server-side from the identity claim, never from client input;
   the SaveChanges interceptor stamps inserts and throws on cross-tenant writes.
6. **Security defaults:** all endpoints require auth except health checks marked
   `[AllowAnonymous]` with a justifying comment. Uploads validated by magic bytes
   (`%PDF`), 20 MB cap, rate-limited. Never log secrets or Confidential data (vendor
   contacts, pricing, invoice contents). All SQL parameterized. No secrets in the repo —
   user-secrets locally, Key Vault in cloud.
7. **Style:** .editorconfig + analyzers are law; nullable enabled; warnings as errors;
   async end-to-end with CancellationToken on all I/O; no `async void`, no `.Result`;
   Conventional Commits (`feat|fix|docs|test|refactor|chore|ci: message`); match existing
   codebase patterns before inventing new ones.
8. **Angular:** standalone components; signals for component state; RxJS for HTTP and
   streams (interceptors; status polling via `interval`+`switchMap`+`takeUntil`); typed
   reactive forms; no logic in templates; HTTP only in services; ESLint + Prettier clean.
9. **Scope discipline:** don't add packages, change the API surface in
   docs/04-architecture.md, or restructure projects unasked — propose instead. New ideas
   go to BACKLOG.md, not into the current task.
10. **Teach on request:** when asked to explain code, explain line by line assuming the
    reader is new to .NET/Angular.
11. **Track work:** when a backlog item is completed, tick it in BACKLOG.md in the same
    commit; add newly discovered work as unchecked items.

## Commands
- Backend: `dotnet build` · `dotnet test` · `dotnet run --project VendorLedger.WebApi`
- Frontend: `cd vendorledger-web && ng serve` · `ng test` · `ng lint`
