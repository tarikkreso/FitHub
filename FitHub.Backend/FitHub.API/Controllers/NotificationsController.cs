using FitHub.Application.Modules.Communication.Notifications.Commands.Create;
using FitHub.Application.Modules.Communication.Notifications.Commands.Delete;
using FitHub.Application.Modules.Communication.Notifications.Commands.Update;
using FitHub.Application.Modules.Communication.Notifications.Queries.GetById;
using FitHub.Application.Modules.Communication.Notifications.Queries.List;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Manager")]
public sealed class NotificationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PageResult<ListNotificationsQueryDto>>> GetNotifications(
        [FromQuery] ListNotificationsQuery query,
        CancellationToken ct)
    {
        return Ok(await sender.Send(query, ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GetNotificationByIdQueryDto>> GetById(int id, CancellationToken ct)
    {
        return Ok(await sender.Send(new GetNotificationByIdQuery { Id = id }, ct));
    }

    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateNotificationCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateNotificationCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteNotificationCommand { Id = id }, ct);
        return NoContent();
    }
}
