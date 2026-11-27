using FitHub.Application.Modules.Workout.Exercises.Commands.Create;
using FitHub.Application.Modules.Workout.Exercises.Commands.Delete;
using FitHub.Application.Modules.Workout.Exercises.Commands.Update;
using FitHub.Application.Modules.Workout.Exercises.Queries.GetById;
using FitHub.Application.Modules.Workout.Exercises.Queries.List;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ExercisesController(ISender sender) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PageResult<ListExercisesQueryDto>>> GetExercises(
        [FromQuery] ListExercisesQuery query,
        CancellationToken ct)
    {
        return Ok(await sender.Send(query, ct));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GetExerciseByIdQueryDto>> GetById(int id, CancellationToken ct)
    {
        return Ok(await sender.Send(new GetExerciseByIdQuery { Id = id }, ct));
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateExerciseCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateExerciseCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteExerciseCommand { Id = id }, ct);
        return NoContent();
    }
}
