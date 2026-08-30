# Contributing / Engineering Standards

Review criteria for every change, including (especially) AI-generated ones.

## Process
- Work is tracked in BACKLOG.md; each branch/PR maps to one backlog item.
- Trunk-based: short-lived `feature/<slug>` branches off `main`; squash-merge via PR;
  `main` is protected and requires green CI.
- Conventional Commits: `feat|fix|docs|test|refactor|chore|ci: message`.
- Definition of Done: code + tests + green CI + BACKLOG.md ticked + docs/ADR updated if a
  decision changed.

## Backend (C#)
- Layout: Config / Common / Entity / Business / WebApi / Tests; dependencies point inward.
- Business logic only in Business logic classes; repositories are internal data access
  implementing IRepository<T,TKey> via BaseRepository; controllers are pass-throughs.
- ApiResult<T> envelope; global exception handler + global fallback authorization policy
  (fails closed for every endpoint type, not just MVC); [AllowAnonymous] only on health
  endpoints with a justifying comment.
- Nullable enabled; warnings as errors; analyzers on; async end-to-end with
  CancellationToken; no async void; no .Result/.Wait().
- EF Core: migrations reviewed like code; no unparameterized SQL; the global tenant
  filter is never bypassed.
- Repository naming describes the action, not the entity (GetAll, not GetInvoices).

## Frontend (Angular)
- Official Angular style guide; standalone components; signals for state; RxJS for
  HTTP/streams; no manual subscribe without takeUntil/async pipe/toSignal.
- Typed reactive forms; no business logic in templates; HTTP only in services; the
  interceptor owns auth token, error mapping, and correlation ID.
- ESLint + Prettier clean before commit.

## Testing
- Business rules and the invoice state machine: unit tests for happy and illegal paths.
- Coverage gate: ≥80% lines on VendorLedger.Business.
- Integration: WebApplicationFactory with test auth; at least one test per controller.
- Extraction accuracy harness threshold must pass before merging schema changes.

## Security
- No secrets in the repo (gitleaks in CI); user-secrets locally, Key Vault in cloud.
- Uploads: %PDF magic bytes, 20 MB cap, authenticated, rate-limited.
- Never log Confidential data (vendor contacts, pricing, invoice contents).
- New external calls or data flows require a threat-model row + ADR.

## Docs
- Decisions → docs/adr/ the same day. Major feature designs → docs/tdd/.
- CHANGELOG.md updated for anything user-visible; SemVer tags for releases.
