using Microsoft.AspNetCore.Mvc;
using VendorLedger.Common;
using VendorLedger.Entity.Dtos;

namespace VendorLedger.WebApi.Controllers;

[ApiController]
[Route("api/v1/hello")]
public sealed class HelloController : ControllerBase
{
    // Connectivity probe only — no business rule, so no BL class (CONTRIBUTING.md
    // layering applies to business logic; the BL pattern starts with the v0.2 domain).
    [HttpGet]
    public ActionResult<ApiResult<HelloResponse>> Get() =>
        Ok(ApiResult.Ok(new HelloResponse(
            $"Hello, {User.Identity?.Name ?? "authenticated user"}!",
            DateTimeOffset.UtcNow)));
}
