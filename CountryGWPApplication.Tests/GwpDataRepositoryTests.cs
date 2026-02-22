using CountryGWPApplication.Data;
using CountryGWPApplication.Models;
using NUnit.Framework;

namespace CountryGWPApplication.Tests;

[TestFixture]
public class GwpDataRepositoryTests
{
    private GwpDataRepository repository = null!;
    private string csvPath = null!;

    [SetUp]
    public void Setup()
    {
        csvPath = Path.Combine(AppContext.BaseDirectory, "gwpByCountry.csv");
        
        // Sample GWP data for testing: Country, Region, Segment, LineOfBusiness, and yearly premiums
        string csvContent = """
            Country,Region,Segment,LineOfBusiness,Y2008,Y2009
            ae,ME,General Insurance,property,1000000,1100000
            ae,ME,General Insurance,transport,500000,550000
            us,NA,General Insurance,property,5000000,5500000
            gb,EU,General Insurance,transport,800000,850000
            """;

        File.WriteAllText(csvPath, csvContent);
        repository = new GwpDataRepository();
    }

    [TearDown]
    public void TearDown()
    {
        if (File.Exists(csvPath))
        {
            File.Delete(csvPath);
        }
    }

    [Test]
    public async Task GetGwpDataAsync_WithValidCountryAndLobs_ReturnsData()
    {
        var country = "ae";
        var lobs = new List<string> { "property" };

        var result = await repository.GetGwpDataAsync(country, lobs);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.GreaterThan(0), "Should have data for ae property");
        Assert.That(result.All(d => d.Country.Equals(country, StringComparison.OrdinalIgnoreCase)), Is.True);
        Assert.That(result.All(d => lobs.Contains(d.LineOfBusiness, StringComparer.OrdinalIgnoreCase)), Is.True);
    }

    [Test]
    public async Task GetGwpDataAsync_WithInvalidCountry_ReturnsEmpty()
    {
        var country = "xx";  // Invalid country code
        var lobs = new List<string> { "property" };

        var result = await repository.GetGwpDataAsync(country, lobs);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetGwpDataAsync_WithCaseInsensitiveCountry_ReturnsData()
    {
        var country = "AE";
        var lobs = new List<string> { "property" };

        var result = await repository.GetGwpDataAsync(country, lobs);

        Assert.That(result.Count, Is.GreaterThan(0), "Should handle case-insensitive country codes");
    }

    [Test]
    public async Task GetGwpDataAsync_WithMultipleLobs_ReturnsFiltered()
    {
        var country = "ae";
        var lobs = new List<string> { "property", "transport" };

        var result = await repository.GetGwpDataAsync(country, lobs);

        Assert.That(result.Count, Is.GreaterThan(0));
        var uniqueLobs = result.Select(d => d.LineOfBusiness.ToLower()).Distinct().ToList();
        Assert.That(uniqueLobs.All(l => lobs.Select(x => x.ToLower()).Contains(l)), Is.True);
    }
}
