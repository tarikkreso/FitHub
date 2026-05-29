namespace FitHub.Application.Common;

public static class SearchPattern
{
    public static string Contains(string value)
    {
        var escaped = value.Trim()
            .Replace(@"\", @"\\")
            .Replace("%", @"\%")
            .Replace("_", @"\_")
            .Replace("[", @"\[");

        return $"%{escaped}%";
    }
}
