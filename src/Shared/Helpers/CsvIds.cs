namespace MediaExpert.Shared.Helpers;

/// <summary>Parses the comma-separated id strings used by the API (e.g. FailTestIDs "1,60,3,2").</summary>
public static class CsvIds
{
    public static IReadOnlyList<int> ParseInts(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Array.Empty<int>();
        }

        var ids = new List<int>();
        foreach (var part in value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (int.TryParse(part, out var id))
            {
                ids.Add(id);
            }
        }

        return ids;
    }
}
