using System.Text.Json;
using FitHub.Application.Modules.Admin.DynamicForms.Models;

namespace FitHub.Application.Modules.Admin.DynamicForms.Queries.ListSubmissions;

public sealed class ListDynamicFormSubmissionsQueryHandler(IAppDbContext ctx, IDynamicFormCatalog catalog)
    : IRequestHandler<ListDynamicFormSubmissionsQuery, PageResult<DynamicFormSubmissionDto>>
{
    public async Task<PageResult<DynamicFormSubmissionDto>> Handle(
        ListDynamicFormSubmissionsQuery request,
        CancellationToken ct)
    {
        if (catalog.Find(request.Key) is null)
        {
            throw new MarketNotFoundException("Dynamic form was not found.");
        }

        var query = ctx.DynamicFormSubmissions
            .AsNoTracking()
            .Where(x => x.FormKey == request.Key)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new
            {
                x.Id,
                x.FormKey,
                x.Summary,
                x.PayloadJson,
                SubmittedBy = x.SubmittedByUser.Name + " " + x.SubmittedByUser.Surname,
                x.CreatedAtUtc
            });

        var total = await query.CountAsync(ct);
        var rows = await query
            .Skip(request.Paging.SkipCount)
            .Take(request.Paging.PageSize)
            .ToListAsync(ct);

        return new PageResult<DynamicFormSubmissionDto>
        {
            Total = total,
            Items = rows.Select(x => new DynamicFormSubmissionDto(
                x.Id,
                x.FormKey,
                x.Summary,
                DeserializeValues(x.PayloadJson),
                x.SubmittedBy,
                x.CreatedAtUtc)).ToList()
        };
    }

    private static IReadOnlyDictionary<string, string?> DeserializeValues(string payloadJson)
    {
        return JsonSerializer.Deserialize<Dictionary<string, string?>>(payloadJson) ?? new Dictionary<string, string?>();
    }
}
