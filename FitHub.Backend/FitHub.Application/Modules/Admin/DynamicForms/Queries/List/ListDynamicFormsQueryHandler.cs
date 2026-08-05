using FitHub.Application.Modules.Admin.DynamicForms.Models;

namespace FitHub.Application.Modules.Admin.DynamicForms.Queries.List;

public sealed class ListDynamicFormsQueryHandler(IDynamicFormCatalog catalog)
    : IRequestHandler<ListDynamicFormsQuery, IReadOnlyList<DynamicFormSummaryDto>>
{
    public Task<IReadOnlyList<DynamicFormSummaryDto>> Handle(ListDynamicFormsQuery request, CancellationToken ct)
    {
        IReadOnlyList<DynamicFormSummaryDto> forms = catalog.Forms
            .Select(x => new DynamicFormSummaryDto(x.Key, x.Title, x.Description))
            .ToList();

        return Task.FromResult(forms);
    }
}
