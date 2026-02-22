using CountryGWPApplication.Models;
using System.Globalization;

namespace CountryGWPApplication.Data;

// GWP data repository implementation that loads data from a CSV file
public class GwpDataRepository : IGwpDataRepository
{
    private static List<GwpData>? gwpData;
    private static readonly object lockObject = new();

    private static List<GwpData> GetGwpData()
    {
        if (gwpData != null)
            return gwpData;

        lock (lockObject)
        {
            if (gwpData != null)
                return gwpData;

            gwpData = LoadDataFromCsv();
            return gwpData;
        }
    }

    // Load data from gwpByCountry.csv file
    private static List<GwpData> LoadDataFromCsv()
    {
        var data = new List<GwpData>();
        var csvPath = Path.Combine(AppContext.BaseDirectory, "gwpByCountry.csv");

        if (!File.Exists(csvPath))
            throw new FileNotFoundException($"gwpByCountry.csv not found at {csvPath}");

        var lines = File.ReadAllLines(csvPath);
        if (lines.Length < 2)
            return data;

        var headers = lines[0].Split(',');
        var yearCols = new Dictionary<int, int>();

        // Find columns with year data (Y2008, Y2009, etc.)
        for (int i = 0; i < headers.Length; i++)
        {
            if (!headers[i].StartsWith("Y"))
                continue;

            if (int.TryParse(headers[i][1..], out var year) && year >= 2008 && year <= 2015)
                yearCols[i] = year;
        }

        // Parse each row and extract premium data for tracked years
        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (string.IsNullOrEmpty(line))
                continue;

            var values = line.Split(',');
            if (values.Length < 4)
                continue;

            var country = values[0].Trim().ToLower();
            var lob = values[3].Trim().ToLower();

            foreach (var (colIdx, year) in yearCols)
            {
                if (colIdx >= values.Length)
                    continue;

                var valueStr = values[colIdx].Trim();
                if (decimal.TryParse(valueStr, NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent,
                    CultureInfo.InvariantCulture, out var premium) && premium > 0)
                {
                    data.Add(new GwpData
                    {
                        Country = country,
                        LineOfBusiness = lob,
                        Year = year,
                        Premium = premium
                    });
                }
            }
        }

        return data;
    }

    public Task<List<GwpData>> GetGwpDataAsync(string country, List<string> lobs)
    {
        var data = GetGwpData();
        var result = data
            .Where(d => d.Country.Equals(country, StringComparison.OrdinalIgnoreCase) &&
                        lobs.Select(l => l.ToLower()).Contains(d.LineOfBusiness.ToLower()))
            .ToList();

        return Task.FromResult(result);
    }
}