namespace FitHub.Application.Modules.Blog.Reactions.Queries.Summary;

/// <summary>
/// Aggregates reaction counts per type in the database, so the result covers every
/// reaction on the post rather than a single (page-size capped) page of rows.
/// </summary>
public sealed class GetReactionsSummaryQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetReactionsSummaryQuery, ReactionsSummaryDto>
{
    public async Task<ReactionsSummaryDto> Handle(GetReactionsSummaryQuery request, CancellationToken ct)
    {
        var counts = await ctx.Reactions
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.BlogPostID == request.BlogPostId)
            .GroupBy(r => r.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        return new ReactionsSummaryDto
        {
            BlogPostId = request.BlogPostId,
            TotalReactions = counts.Sum(x => x.Count),
            ByType = counts.ToDictionary(x => x.Type, x => x.Count)
        };
    }
}
