using CountryGWPApplication.Models;

namespace CountryGWPApplication.Services;

// Service interface for GWP business logic
public interface IGwpService
{
    // Calculate average GWP for a country and lines of business (2008-2015)
    Task<GwpResponse> CalculateAverageGwpAsync(GwpRequest request);
}
