using FitHub.Application.Modules.Admin.AdminHome.Queries.GetSummary;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Manager")]
public sealed class AdminHomeController(ISender sender) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<GetAdminHomeSummaryQueryDto>> GetSummary(CancellationToken ct)
    {
        return Ok(await sender.Send(new GetAdminHomeSummaryQuery(), ct));
    }
}
