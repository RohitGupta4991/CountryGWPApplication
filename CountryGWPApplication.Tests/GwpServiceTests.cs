using CountryGWPApplication.Data;
using CountryGWPApplication.Models;
using CountryGWPApplication.Services;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using NUnit.Framework;

namespace CountryGWPApplication.Tests;

[TestFixture]
public class GwpServiceTests
{
    private Mock<IGwpDataRepository> repositoryMock = null!;
    private IMemoryCache cache = null!;
    private GwpService service = null!;

    [SetUp]
    public void Setup()
    {
        repositoryMock = new Mock<IGwpDataRepository>();
        cache = new MemoryCache(new MemoryCacheOptions());
        service = new GwpService(repositoryMock.Object, cache);
    }

    [TearDown]
    public void TearDown()
    {
        cache?.Dispose();
    }

    [Test]
    public async Task CalculateAverageGwpAsync_WithValidRequest_ReturnsAverages()
    {
        // Arrange
        var request = new GwpRequest { Country = "ae", Lob = new List<string> { "property" } };
        var mockData = new List<GwpData>
        {
            new GwpData { Country = "ae", LineOfBusiness = "property", Year = 2008, Premium = 100000 },
            new GwpData { Country = "ae", LineOfBusiness = "property", Year = 2009, Premium = 200000 },
            new GwpData { Country = "ae", LineOfBusiness = "property", Year = 2010, Premium = 300000 },
        };

        repositoryMock.Setup(r => r.GetGwpDataAsync(It.IsAny<string>(), It.IsAny<List<string>>()))
            .ReturnsAsync(mockData);

        // Act
        var result = await service.CalculateAverageGwpAsync(request);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.GreaterThan(0));
        Assert.That(result["property"], Is.EqualTo(200000m));
    }

    [Test]
    public async Task CalculateAverageGwpAsync_WithMultipleLobs_ReturnsMultipleAverages()
    {
        // Arrange
        var request = new GwpRequest { Country = "ae", Lob = new List<string> { "property", "transport" } };
        var mockData = new List<GwpData>
        {
            new GwpData { Country = "ae", LineOfBusiness = "property", Year = 2008, Premium = 100000 },
            new GwpData { Country = "ae", LineOfBusiness = "property", Year = 2009, Premium = 200000 },
            new GwpData { Country = "ae", LineOfBusiness = "transport", Year = 2008, Premium = 50000 },
            new GwpData { Country = "ae", LineOfBusiness = "transport", Year = 2009, Premium = 150000 },
        };

        repositoryMock.Setup(r => r.GetGwpDataAsync(It.IsAny<string>(), It.IsAny<List<string>>()))
            .ReturnsAsync(mockData);

        // Act
        var result = await service.CalculateAverageGwpAsync(request);

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result["property"], Is.EqualTo(150000m));
        Assert.That(result["transport"], Is.EqualTo(100000m));
    }

    [Test]
    public void CalculateAverageGwpAsync_WithNoDataFound_ThrowsInvalidOperationException()
    {
        // Arrange
        var request = new GwpRequest { Country = "invalid", Lob = new List<string> { "property" } };
        repositoryMock.Setup(r => r.GetGwpDataAsync(It.IsAny<string>(), It.IsAny<List<string>>()))
            .ReturnsAsync(new List<GwpData>());

        // Act & Assert
        Assert.ThrowsAsync<InvalidOperationException>(async () => await service.CalculateAverageGwpAsync(request));
    }

    [Test]
    public async Task CalculateAverageGwpAsync_ReturnsCachedResultOnSecondCall()
    {
        // Arrange
        var request = new GwpRequest { Country = "ae", Lob = new List<string> { "property" } };
        var mockData = new List<GwpData>
        {
            new GwpData { Country = "ae", LineOfBusiness = "property", Year = 2008, Premium = 100000 },
        };

        repositoryMock.Setup(r => r.GetGwpDataAsync(It.IsAny<string>(), It.IsAny<List<string>>()))
            .ReturnsAsync(mockData);

        // Act
        var result1 = await service.CalculateAverageGwpAsync(request);
        var result2 = await service.CalculateAverageGwpAsync(request);

        // Assert
        Assert.That(result1, Is.EqualTo(result2));
        repositoryMock.Verify(r => r.GetGwpDataAsync(It.IsAny<string>(), It.IsAny<List<string>>()), Times.Once);
    }
}
