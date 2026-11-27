using FitHub.Application.Modules.Workout.Workouts.Commands.Create;
using FitHub.Application.Modules.Workout.Workouts.Commands.Delete;
using FitHub.Application.Modules.Workout.Workouts.Commands.Update;
using FitHub.Application.Modules.Workout.Workouts.Queries.GetById;
using FitHub.Application.Modules.Workout.Workouts.Queries.List;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class WorkoutsController(ISender sender) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PageResult<ListWorkoutsQueryDto>>> GetWorkouts(
        [FromQuery] ListWorkoutsQuery query,
        CancellationToken ct)
    {
        return Ok(await sender.Send(query, ct));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GetWorkoutByIdQueryDto>> GetById(int id, CancellationToken ct)
    {
        return Ok(await sender.Send(new GetWorkoutByIdQuery { Id = id }, ct));
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateWorkoutCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateWorkoutCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteWorkoutCommand { Id = id }, ct);
        return NoContent();
    }
}
