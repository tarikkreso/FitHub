namespace FitHub.Application.Modules.Blog.Categories.Queries.List;

/// <summary>
/// Lookup list of blog categories, used to populate category dropdowns
/// (post create/edit form and the admin list filter).
/// </summary>
public sealed class ListBlogCategoriesQuery : IRequest<IReadOnlyList<BlogCategoryDto>>
{
}
