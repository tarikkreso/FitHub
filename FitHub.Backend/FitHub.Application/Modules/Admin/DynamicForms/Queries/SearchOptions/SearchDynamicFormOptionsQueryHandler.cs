namespace FitHub.Application.Modules.Admin.DynamicForms.Queries.SearchOptions;

public sealed class SearchDynamicFormOptionsQueryHandler
    : IRequestHandler<SearchDynamicFormOptionsQuery, IReadOnlyList<string>>
{
    public Task<IReadOnlyList<string>> Handle(SearchDynamicFormOptionsQuery request, CancellationToken ct)
    {
        if (!request.Source.Equals("cities", StringComparison.OrdinalIgnoreCase))
        {
            throw new MarketNotFoundException("Dynamic form options source was not found.");
        }

        return Task.FromResult(DynamicFormOptionsCatalog.SearchCities(request.Search));
    }
}
