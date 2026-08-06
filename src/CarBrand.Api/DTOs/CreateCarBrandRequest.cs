using System.ComponentModel.DataAnnotations;

namespace CarBrand.Api.DTOs;

public class CreateCarBrandRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;
    
    [Range(1800, 2100)]
    public int Year { get; set; }
}