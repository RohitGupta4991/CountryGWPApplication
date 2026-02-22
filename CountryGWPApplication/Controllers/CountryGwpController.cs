using CountryGWPApplication.Models;
using CountryGWPApplication.Services;
using Microsoft.AspNetCore.Mvc;

namespace CountryGWPApplication.Controllers;

// Controller for GWP operations
[ApiController]
[Route("server/api/gwp")]
public class CountryGwpController : ControllerBase
{
    private readonly IGwpService gwpService;
    private readonly ILogger<CountryGwpController> logger;

    public CountryGwpController(IGwpService gwpService, ILogger<CountryGwpController> logger)
    {
        this.gwpService = gwpService;
        this.logger = logger;
    }

    // Calculate average GWP for a country and lines of busniess
    [HttpPost("avg")]
    [ProducesResponseType(typeof(GwpResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CalculateAverageGwp([FromBody] GwpRequest request)
    {
        try
        {
            var response = await gwpService.CalculateAverageGwpAsync(request);

            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Operation failed for country {Country}", request.Country);
            return BadRequest(ApiErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error calculating GWP");
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiErrorResponse("An unexpected error occurred"));
        }
    }

    private static ApiResponse<object> ApiErrorResponse(string message) =>
        new()
        {
            Success = false,
            Message = message,
            Errors = new List<string> { message }
        };
}
