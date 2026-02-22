using CountryGWPApplication.Models;

namespace CountryGWPApplication.Data;

// Repository interface for accessing GWP data
public interface IGwpDataRepository
{
    // Get GWP data for a country and LOBs
    Task<List<GwpData>> GetGwpDataAsync(string country, List<string> lobs);
}
