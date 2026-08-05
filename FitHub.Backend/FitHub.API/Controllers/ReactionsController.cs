using FitHub.Application.Modules.Blog.Reactions.Commands.Create;
using FitHub.Application.Modules.Blog.Reactions.Commands.Delete;
using FitHub.Application.Modules.Blog.Reactions.Queries.GetById;
using FitHub.Application.Modules.Blog.Reactions.Queries.List;
using FitHub.Application.Modules.Blog.Reactions.Queries.Summary;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ReactionsController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateReactionCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    // Blog posts are readable anonymously, so the reactions shown alongside them must be too.
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GetReactionByIdQueryDto>> GetById(int id, CancellationToken ct)
    {
        var reaction = await sender.Send(new GetReactionByIdQuery { Id = id }, ct);
        return Ok(reaction);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PageResult<ReactionListItemDto>>> List([FromQuery] ListReactionsQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return Ok(result);
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteReactionCommand { Id = id }, ct);
        return NoContent();
    }

    /// <summary>
    /// Get reaction counts grouped by type for a specific blog post
    /// </summary>
    [AllowAnonymous]
    [HttpGet("summary/{blogPostId:int}")]
    public async Task<ActionResult<ReactionsSummaryDto>> GetSummary(int blogPostId, CancellationToken ct)
    {
        return Ok(await sender.Send(new GetReactionsSummaryQuery { BlogPostId = blogPostId }, ct));
    }
}
