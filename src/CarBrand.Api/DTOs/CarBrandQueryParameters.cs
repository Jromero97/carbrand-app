using System.ComponentModel.DataAnnotations;

namespace CarBrand.Api.DTOs;

public class CarBrandQueryParameters
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
