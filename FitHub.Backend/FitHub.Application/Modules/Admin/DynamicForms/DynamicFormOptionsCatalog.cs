namespace FitHub.Application.Modules.Admin.DynamicForms;

public static class DynamicFormOptionsCatalog
{
    public static readonly IReadOnlyList<string> Cities =
    [
        "Sarajevo",
        "Mostar",
        "Banja Luka",
        "Tuzla",
        "Zenica",
        "Bihac",
        "Brcko",
        "Trebinje",
        "Travnik",
        "Doboj",
        "Prijedor",
        "Bijeljina",
        "Cazin",
        "Gorazde",
        "Konjic"
    ];

    public static IReadOnlyList<string> SearchCities(string? search, int take = 10)
    {
        var query = Cities.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(city => city.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        return query
            .OrderBy(city => city)
            .Take(take)
            .ToList();
    }

    public static bool IsValidOption(string source, string value)
    {
        return source.Equals("cities", StringComparison.OrdinalIgnoreCase)
            && Cities.Any(city => city.Equals(value, StringComparison.OrdinalIgnoreCase));
    }
}
