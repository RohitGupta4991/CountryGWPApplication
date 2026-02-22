namespace CountryGWPApplication.Models;

// Represents GWP data for a specific country, year, and line of business
public class GwpData
{
    public string Country { get; set; } = null!;
    public string LineOfBusiness { get; set; } = null!;
    public int Year { get; set; }
    public decimal Premium { get; set; }
}