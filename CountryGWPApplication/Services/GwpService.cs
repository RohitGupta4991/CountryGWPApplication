using CountryGWPApplication.Data;
using CountryGWPApplication.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CountryGWPApplication.Services;

// Service for calculating GWP averages
public class GwpService : IGwpService
{
    private readonly IGwpDataRepository repository;
    private readonly IMemoryCache cache;
    private const string CacheKeyPrefix = "gwp_";
    private const int CacheDurationMinutes = 10;

    public GwpService(IGwpDataRepository repository, IMemoryCache cache)
    {
        this.repository = repository;
        this.cache = cache;
    }

    public async Task<GwpResponse> CalculateAverageGwpAsync(GwpRequest request)
    {
        //ValidateRequest(request);

        var cacheKey = GenerateCacheKey(request);

        if (cache.TryGetValue(cacheKey, out GwpResponse? cachedResponse) && cachedResponse != null)
        {
            return cachedResponse;
        }

        var response = await CalculateResponseAsync(request);

        CacheResponse(cacheKey, response);

        return response;
    }

    private static void ValidateRequest(GwpRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Country))
            throw new ArgumentException("Country cannot be empty", nameof(request.Country));

        if (request.Lob == null || request.Lob.Count == 0)
            throw new ArgumentException("At least one line of business must be specified", nameof(request.Lob));
    }

    private async Task<GwpResponse> CalculateResponseAsync(GwpRequest request)
    {
        var gwpData = await repository.GetGwpDataAsync(request.Country, request.Lob);

        if (gwpData.Count == 0)
            throw new InvalidOperationException($"No GWP data found for country '{request.Country}' and the specified lines of business");

        return CalculateAveragesByLob(gwpData);
    }

    private static GwpResponse CalculateAveragesByLob(IEnumerable<GwpData> gwpData)
    {
        var response = new GwpResponse();
        var groupedByLob = gwpData.GroupBy(d => d.LineOfBusiness);

        foreach (var lobGroup in groupedByLob)
        {
            var average = lobGroup.Average(d => d.Premium);
            response[lobGroup.Key] = Math.Round(average, 1);
        }

        return response;
    }

    private void CacheResponse(string cacheKey, GwpResponse response)
    {
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(CacheDurationMinutes));

        cache.Set(cacheKey, response, cacheOptions);
    }

    private static string GenerateCacheKey(GwpRequest request)
    {
        var sortedLobs = request.Lob.OrderBy(l => l).ToList();
        var lobKey = string.Join("_", sortedLobs.Select(l => l.ToLower()));
        return $"{CacheKeyPrefix}{request.Country.ToLower()}_{lobKey}";
    }
}
