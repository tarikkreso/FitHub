using FitHub.Application.Common;

namespace FitHub.Application.Modules.Blog.BlogPosts.Queries.List;

public sealed class ListBlogPostsQuery : BasePagedQuery<BlogPostListItemDto>
{
    /// <summary>Free-text match over title and content.</summary>
    public string? Search { get; init; }

    public int? CategoryId { get; init; }

    /// <summary>Filter by author.</summary>
    public int? UserId { get; init; }

    /// <summary>Only posts created on or after this date (inclusive).</summary>
    public DateTime? CreatedFrom { get; init; }

    /// <summary>Only posts created on or before this date (inclusive, whole day).</summary>
    public DateTime? CreatedTo { get; init; }
}
