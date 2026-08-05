namespace FitHub.Application.Modules.Admin.Workflows.Queries.List;

public sealed class ListWorkflowsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListWorkflowsQuery, PageResult<WorkflowDto>>
{
    public async Task<PageResult<WorkflowDto>> Handle(ListWorkflowsQuery request, CancellationToken ct)
    {
        var q = ctx.Workflows.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);
            q = q.Where(x =>
                EF.Functions.Like(x.Title, pattern, @"\") ||
                EF.Functions.Like(x.Description, pattern, @"\"));
        }

        if (request.IsActive.HasValue)
            q = q.Where(x => x.IsActive == request.IsActive.Value);

        var projection = q
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new WorkflowDto
            {
                Id = x.Id,
                Key = x.Key,
                Title = x.Title,
                Subtitle = x.Subtitle,
                Description = x.Description,
                Icon = x.Icon,
                IsActive = x.IsActive,
                TriggerKey = x.TriggerKey,
                CreatedAtUtc = x.CreatedAtUtc
            });

        return await PageResult<WorkflowDto>.FromQueryableAsync(projection, request.Paging, ct);
    }
}
