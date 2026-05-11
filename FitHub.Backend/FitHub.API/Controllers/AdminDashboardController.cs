using FitHub.Application.Modules.Admin.Dashboard.Queries.Summary;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/admin/dashboard")]
[Authorize(Roles = "Admin")]
public sealed class AdminDashboardController(ISender sender) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<GetAdminDashboardSummaryQueryDto>> Summary(CancellationToken ct)
    {
        return Ok(await sender.Send(new GetAdminDashboardSummaryQuery(), ct));
    }
}
