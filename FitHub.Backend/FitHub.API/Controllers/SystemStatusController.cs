using FitHub.Application.Modules.Admin.System.Commands.TriggerProcess;
using FitHub.Application.Modules.Admin.System.Processes;
using FitHub.Application.Modules.Admin.System.Queries.Processes;
using FitHub.Application.Modules.Admin.System.Queries.Status;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/admin/system")]
[Authorize(Roles = "Admin")]
public sealed class SystemStatusController(ISender sender) : ControllerBase
{
    [HttpGet("status")]
    public async Task<ActionResult<SystemStatusDto>> Status(CancellationToken ct)
    {
        return Ok(await sender.Send(new GetSystemStatusQuery(), ct));
    }

    [HttpGet("processes")]
    public async Task<ActionResult<IReadOnlyList<SystemProcessDto>>> Processes(CancellationToken ct)
    {
        return Ok(await sender.Send(new GetSystemProcessesQuery(), ct));
    }

    [HttpPost("processes/{key}/trigger")]
    public async Task<ActionResult<SystemProcessTriggerResultDto>> TriggerProcess(string key, CancellationToken ct)
    {
        return Ok(await sender.Send(new TriggerSystemProcessCommand(key), ct));
    }
}
