using FitHub.Application.Modules.Communication.MyNotifications;
using FitHub.Application.Modules.Communication.MyNotifications.Commands.Delete;
using FitHub.Application.Modules.Communication.MyNotifications.Commands.MarkAllRead;
using FitHub.Application.Modules.Communication.MyNotifications.Commands.MarkRead;
using FitHub.Application.Modules.Communication.MyNotifications.Commands.Preferences;
using FitHub.Application.Modules.Communication.MyNotifications.Queries.List;
using FitHub.Application.Modules.Communication.MyNotifications.Queries.Preferences;
using FitHub.Application.Modules.Communication.MyNotifications.Queries.UnreadCount;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/my-notifications")]
[Authorize]
public sealed class MyNotificationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PageResult<ListMyNotificationsQueryDto>>> GetMyNotifications(
        [FromQuery] ListMyNotificationsQuery query,
        CancellationToken ct)
    {
        return Ok(await sender.Send(query, ct));
    }

    [HttpGet("unread-count")]
    public async Task<ActionResult<GetMyUnreadCountQueryDto>> GetUnreadCount(CancellationToken ct)
    {
        return Ok(await sender.Send(new GetMyUnreadCountQuery(), ct));
    }

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id, CancellationToken ct)
    {
        await sender.Send(new MarkMyNotificationCommand { Id = id, IsRead = true }, ct);
        return NoContent();
    }

    [HttpPut("{id:int}/unread")]
    public async Task<IActionResult> MarkUnread(int id, CancellationToken ct)
    {
        await sender.Send(new MarkMyNotificationCommand { Id = id, IsRead = false }, ct);
        return NoContent();
    }

    [HttpPut("read-all")]
    public async Task<ActionResult<object>> MarkAllRead(CancellationToken ct)
    {
        var updated = await sender.Send(new MarkAllMyNotificationsReadCommand(), ct);
        return Ok(new { updated });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteMyNotificationCommand { Id = id }, ct);
        return NoContent();
    }

    [HttpGet("preferences")]
    public async Task<ActionResult<MyNotificationRules>> GetPreferences(CancellationToken ct)
    {
        return Ok(await sender.Send(new GetMyNotificationPreferencesQuery(), ct));
    }

    [HttpPut("preferences")]
    public async Task<IActionResult> UpdatePreferences(UpdateMyNotificationPreferencesCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
        return NoContent();
    }
}
