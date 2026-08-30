using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using VendorLedger.WebApi.Infrastructure;

namespace VendorLedger.Tests.Integration;

/// <summary>
/// Threat-model guard: the header-based Test authentication scheme is an auth bypass if
/// it ever reaches a deployed environment. These tests pin the behavior independently of
/// the if-statement in Program.cs staying intact.
/// </summary>
public sealed class ProductionAuthGuardTests
{
    [Fact]
    public async Task TestScheme_IsNotRegistered_OutsideDevelopment()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Production"));

        var schemes = factory.Services.GetRequiredService<IAuthenticationSchemeProvider>();

        Assert.Null(await schemes.GetSchemeAsync(TestAuthenticationHandler.SchemeName));
    }

    [Fact]
    public async Task Hello_WithTestAuthHeader_Returns401_OutsideDevelopment()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Production"));
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", "Test alice");

        using var response = await client.GetAsync("/api/v1/hello");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
