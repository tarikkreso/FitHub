using FitHub.Application.Modules.FitnessCenters.Commands.Create;
using FitHub.Application.Modules.FitnessCenters.Commands.Delete;
using FitHub.Application.Modules.FitnessCenters.Commands.Update;
using FitHub.Application.Modules.FitnessCenters.Queries.GetById;
using FitHub.Application.Modules.FitnessCenters.Queries.List;
using Microsoft.AspNetCore.Mvc;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FitnessCentersController(ISender sender) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PageResult<ListFitnessCentersQueryDto>>> GetFitnessCenters(
        [FromQuery] ListFitnessCentersQuery query,
        CancellationToken ct)
    {
        return Ok(await sender.Send(query, ct));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GetFitnessCenterByIdQueryDto>> GetById(int id, CancellationToken ct)
    {
        return Ok(await sender.Send(new GetFitnessCenterByIdQuery { Id = id }, ct));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateFitnessCenterCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateFitnessCenterCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteFitnessCenterCommand { Id = id }, ct);
        return NoContent();
    }
}
