using FitHub.Application.Modules.Admin.Workflows.Commands.Create;
using FitHub.Application.Modules.Admin.Workflows.Commands.Delete;
using FitHub.Application.Modules.Admin.Workflows.Commands.ToggleStatus;
using FitHub.Application.Modules.Admin.Workflows.Queries.List;
using Microsoft.AspNetCore.Authorization;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Roles = "Admin")]
public sealed class WorkflowsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PageResult<WorkflowDto>>> List(
        [FromQuery] ListWorkflowsQuery query, CancellationToken ct)
    {
        return Ok(await sender.Send(query, ct));
    }

    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateWorkflowCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(List), new { id }, new { id });
    }

    /// <summary>Activates a paused workflow, or pauses an active one.</summary>
    [HttpPost("{id:int}/toggle")]
    public async Task<ActionResult<object>> Toggle(int id, CancellationToken ct)
    {
        var isActive = await sender.Send(new ToggleWorkflowStatusCommand { Id = id }, ct);
        return Ok(new { id, isActive });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteWorkflowCommand { Id = id }, ct);
        return NoContent();
    }
}
