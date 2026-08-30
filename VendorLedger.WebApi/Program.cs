using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using VendorLedger.Config;
using VendorLedger.WebApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection(AuthOptions.SectionName));
var authOptions = builder.Configuration.GetSection(AuthOptions.SectionName).Get<AuthOptions>() ?? new AuthOptions();

// JWT bearer is registered in EVERY environment so the Entra External ID cutover is a
// pure configuration change (user-secrets/Key Vault), not a code change.
var authBuilder = builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = authOptions.Authority;
        options.Audience = authOptions.Audience;
    });

if (builder.Environment.IsDevelopment())
{
    // Development ONLY: header-based Test scheme becomes the default so the API is
    // exercisable before Entra exists (see TestAuthenticationHandler). The startup
    // guard below fails fast if this scheme ever exists outside Development.
    authBuilder.AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
        TestAuthenticationHandler.SchemeName, displayName: null, configureOptions: null);
    builder.Services.Configure<AuthenticationOptions>(options =>
    {
        options.DefaultAuthenticateScheme = TestAuthenticationHandler.SchemeName;
        options.DefaultChallengeScheme = TestAuthenticationHandler.SchemeName;
    });
}

// Fail closed: every endpoint requires an authenticated user unless explicitly marked
// [AllowAnonymous]. A fallback policy (not an MVC filter) so it also covers minimal
// APIs and health checks — see CONTRIBUTING.md.
builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
// Required backstop for parameterless UseExceptionHandler(); GlobalExceptionHandler
// always handles, so clients still see the ApiResult envelope, never bare ProblemDetails.
builder.Services.AddProblemDetails();

var app = builder.Build();

// Startup guard (threat model): the header-based Test scheme is an auth bypass if it
// ever reaches a deployed environment. Fail fast rather than trust the if-statement above.
if (!app.Environment.IsDevelopment())
{
    var schemeProvider = app.Services.GetRequiredService<IAuthenticationSchemeProvider>();
    if (await schemeProvider.GetSchemeAsync(TestAuthenticationHandler.SchemeName) is not null)
    {
        throw new InvalidOperationException(
            "The Test authentication scheme must never be registered outside Development.");
    }
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// [AllowAnonymous] justification (CONTRIBUTING.md): /healthz is the liveness probe —
// Azure health probes and uptime monitors cannot send bearer tokens. Liveness only;
// it reveals nothing beyond process-is-up.
app.MapHealthChecks("/healthz").AllowAnonymous();

app.MapControllers();

app.Run();

/// <summary>Exposes the entry point to WebApplicationFactory integration tests.</summary>
public partial class Program;
