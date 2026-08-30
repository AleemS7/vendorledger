namespace VendorLedger.Config;

/// <summary>
/// Binds the "Auth" configuration section. Placeholder values live in appsettings.json;
/// real Entra External ID values arrive via user-secrets locally and Key Vault in cloud
/// (CONTRIBUTING.md security rules) — never committed to the repo.
/// </summary>
public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    /// <summary>OIDC authority (the Entra External ID tenant endpoint).</summary>
    public string Authority { get; set; } = string.Empty;

    /// <summary>Expected audience of inbound access tokens (the API app registration).</summary>
    public string Audience { get; set; } = string.Empty;
}
