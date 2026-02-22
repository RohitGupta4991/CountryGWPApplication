using System.ComponentModel.DataAnnotations;

namespace CountryGWPApplication.Models;

// Request model for calculating average GWP by country and line of business
public class GwpRequest
{
    [Required(ErrorMessage = "Country is required")]
    public string Country { get; set; } = null!;


    [Required(ErrorMessage = "At least one line of business is required")]
    [MinLength(1, ErrorMessage = "At least one line of business is required")]
    public List<string> Lob { get; set; } = new();
}
