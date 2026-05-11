using FitHub.Application.Modules.Admin.Reports.Queries.Generate;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/admin/reports")]
[Authorize(Roles = "Admin")]
public sealed class AdminReportsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GetAdminReportQueryDto>> Get([FromQuery] GetAdminReportQuery query, CancellationToken ct)
    {
        return Ok(await sender.Send(query, ct));
    }
}
