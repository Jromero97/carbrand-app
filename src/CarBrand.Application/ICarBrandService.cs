namespace CarBrand.Application;

public interface ICarBrandService
{
    Task<PagedResult<Domain.CarBrand>> GetAllCarBrandsAsync(int page, int pageSize);
    Task<Domain.CarBrand?> GetCarBrandByIdAsync(int id);

    /// <exception cref="CarBrandNameAlreadyExistsException">Another brand already uses this name.</exception>
    Task<Domain.CarBrand> CreateCarBrandAsync(Domain.CarBrand carBrand);

    /// <exception cref="CarBrandNameAlreadyExistsException">Another brand already uses this name.</exception>
    Task<Domain.CarBrand?> UpdateCarBrandAsync(int id, Domain.CarBrand carBrand);

    Task<bool> DeleteCarBrandAsync(int id);
}
