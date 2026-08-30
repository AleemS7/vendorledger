# Threat Model (STRIDE-lite)

Trust boundaries: browser↔API · API↔SQL · API↔Databricks · user↔Entra.

| Threat | Vector | Mitigation | Status |
|---|---|---|---|
| Spoofing | Forged identity to API | Entra OIDC+PKCE in SPA; JWT bearer validation (issuer, audience, lifetime, signature) | Planned |
| Spoofing | Client-supplied tenant | TenantId only from server-resolved claim; request-supplied tenant values ignored | Planned |
| Tampering | Cross-tenant read/write | EF global tenant filter + SaveChanges interceptor (throws); unit test proves it | Planned |
| Tampering | Malicious upload | %PDF magic bytes, 20MB cap, authenticated, rate-limited; AV scan accepted risk (free tier), noted here | Accepted risk |
| Tampering | SQL injection | EF parameterization; no raw SQL; warehouse queries parameterized | Planned |
| Repudiation | Disputed approvals | Append-only AuditEvent on every state change with actor + UTC | Planned |
| Info disclosure | Secrets leakage | No secrets in repo; gitleaks in CI; user-secrets/Key Vault; SQL public access denied, Entra-only auth | Planned |
| Info disclosure | Confidential data in logs | Logging policy excludes vendor contacts/pricing/invoice content; enforced in reviews | Planned |
| Info disclosure | Demo tenant leaking real data | Demo data synthetic only; reseed job; release checklist item | Planned |
| DoS | Upload/extraction flooding | Rate limiting on upload; bounded polling; Free Edition quotas cap blast radius | Planned |
| Elevation | Role bypass | Global authorize filter; policy per role; [AllowAnonymous] only on /healthz with comment | Planned |
| Elevation | Databricks credential theft | OAuth M2M service principal, least privilege to one Volume/Job/Warehouse; secret in Key Vault; rotation in runbook | Planned |

Release gate: every row Planned→Done or explicitly Accepted before v1.0.
