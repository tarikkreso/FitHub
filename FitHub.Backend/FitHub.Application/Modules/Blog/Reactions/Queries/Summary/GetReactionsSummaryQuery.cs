namespace FitHub.Application.Modules.Blog.Reactions.Queries.Summary;

public sealed class GetReactionsSummaryQuery : IRequest<ReactionsSummaryDto>
{
    public required int BlogPostId { get; init; }
}
