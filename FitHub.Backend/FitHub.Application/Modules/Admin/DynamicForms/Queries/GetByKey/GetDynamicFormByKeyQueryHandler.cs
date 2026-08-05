using FitHub.Application.Modules.Admin.DynamicForms.Models;

namespace FitHub.Application.Modules.Admin.DynamicForms.Queries.GetByKey;

public sealed class GetDynamicFormByKeyQueryHandler(IDynamicFormCatalog catalog)
    : IRequestHandler<GetDynamicFormByKeyQuery, DynamicFormDefinitionDto>
{
    public Task<DynamicFormDefinitionDto> Handle(GetDynamicFormByKeyQuery request, CancellationToken ct)
    {
        var form = catalog.Find(request.Key)
            ?? throw new MarketNotFoundException("Dynamic form was not found.");

        return Task.FromResult(form);
    }
}
