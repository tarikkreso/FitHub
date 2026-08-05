namespace FitHub.Application.Modules.Blog.Reactions.Queries.Summary;

public sealed class ReactionsSummaryDto
{
    public int BlogPostId { get; init; }

    /// <summary>Total number of reactions on the post.</summary>
    public int TotalReactions { get; init; }

    /// <summary>Reaction count per type, aggregated in the database.</summary>
    public required IReadOnlyDictionary<string, int> ByType { get; init; }
}
