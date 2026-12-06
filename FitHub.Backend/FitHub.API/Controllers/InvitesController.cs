using FitHub.Application.Modules.Auth.AccountTokens.Commands.Invite;
using FitHub.Application.Modules.Auth.AccountTokens.Queries.MyInvites;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class InvitesController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Invite(InviteFriendCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<List<MyInviteDto>>> MyInvites(CancellationToken ct)
    {
        return Ok(await sender.Send(new ListMyInvitesQuery(), ct));
    }
}
