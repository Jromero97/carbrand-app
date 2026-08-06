namespace CarBrand.Application;

public class CarBrandService : ICarBrandService
{
    private readonly ICarBrandRepository _repository;

    public CarBrandService(ICarBrandRepository repository)
    {
        _repository = repository;
    }

    public Task<PagedResult<Domain.CarBrand>> GetAllCarBrandsAsync(int page, int pageSize)
    {
        return _repository.GetAllCarBrandsAsync(page, pageSize);
    }

    public Task<Domain.CarBrand?> GetCarBrandByIdAsync(int id)
    {
        return _repository.GetCarBrandByIdAsync(id);
    }

    public async Task<Domain.CarBrand> CreateCarBrandAsync(Domain.CarBrand carBrand)
    {
        if (await _repository.ExistsByNameAsync(carBrand.Name))
        {
            throw new CarBrandNameAlreadyExistsException(carBrand.Name);
        }

        return await _repository.AddCarBrandAsync(carBrand);
    }

    public async Task<Domain.CarBrand?> UpdateCarBrandAsync(int id, Domain.CarBrand carBrand)
    {
        if (await _repository.ExistsByNameAsync(carBrand.Name, excludingId: id))
        {
            throw new CarBrandNameAlreadyExistsException(carBrand.Name);
        }

        return await _repository.UpdateCarBrandAsync(id, carBrand);
    }

    public Task<bool> DeleteCarBrandAsync(int id)
    {
        return _repository.DeleteCarBrandAsync(id);
    }
}
