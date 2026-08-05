using CategoryEntity = FitHub.Domain.Entities.Blog.Categories;

namespace FitHub.Application.Modules.Blog.Categories.Queries.List;

public sealed class ListBlogCategoriesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListBlogCategoriesQuery, IReadOnlyList<BlogCategoryDto>>
{
    public async Task<IReadOnlyList<BlogCategoryDto>> Handle(ListBlogCategoriesQuery request, CancellationToken ct)
    {
        return await ctx.Categories
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.Title)
            .Select(c => new BlogCategoryDto
            {
                Id = c.CategoryID,
                Title = c.Title
            })
            .ToListAsync(ct);
    }
}
