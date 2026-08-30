# Changelog

All notable changes to VendorLedger. Format: Keep a Changelog; versioning: SemVer.

## [Unreleased]
### Added
- Project specs: vision, requirements, domain model, architecture, threat model,
  test strategy, release plan, ADRs 0001–0004, backlog.
- Solution scaffold: six .NET 10 projects (Config/Common/Entity/Business/WebApi/Tests)
  and Angular 22 + Material workspace.
- Engineering standards enforcement: .editorconfig + Directory.Build.props (nullable,
  warnings-as-errors, .NET analyzers, code style in build); angular-eslint + Prettier.
- CI pipeline (`ci.yml`): .NET build/test, Angular lint/format-check/build, CodeQL
  (C# + JS/TS), gitleaks; CI badge in README.
- API skeleton: `GET /api/v1/hello` behind JWT bearer auth (authority/audience bound
  from `Auth` config via `AuthOptions`; placeholders until Entra External ID exists),
  anonymous `/healthz` liveness probe, `ApiResult<T>` envelope, global exception
  handler, global fallback authorization policy (fail closed), Development-only
  header-based test authentication with a startup guard + tests preventing it outside
  Development; WebApplicationFactory integration tests.
