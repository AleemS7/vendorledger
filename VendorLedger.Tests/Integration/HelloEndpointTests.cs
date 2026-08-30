using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using VendorLedger.Common;
using VendorLedger.Entity.Dtos;

namespace VendorLedger.Tests.Integration;

/// <summary>
/// WebApplicationFactory defaults to the Development environment, so the Test
/// authentication scheme is registered and is the default — matching local runs.
/// </summary>
public sealed class HelloEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Healthz_WithoutAuth_Returns200()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/healthz");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Hello_WithoutAuth_Returns401()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/v1/hello");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Hello_WithTestAuth_Returns200WithEnvelope()
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", "Test alice");

        using var response = await client.GetAsync("/api/v1/hello");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var envelope = await response.Content.ReadFromJsonAsync<ApiResult<HelloResponse>>();
        Assert.NotNull(envelope);
        Assert.True(envelope.Success);
        Assert.Null(envelope.Error);
        Assert.NotNull(envelope.Data);
        Assert.Contains("alice", envelope.Data.Message, StringComparison.Ordinal);
    }
}
