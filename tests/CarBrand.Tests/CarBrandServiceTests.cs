using CarBrand.Application;
using Moq;

namespace CarBrand.Tests;

public class CarBrandServiceTests
{
    [Fact]
    public async Task CreateCarBrandAsync_WithUniqueName_ShouldPersist()
    {
        var repositoryMock = new Mock<ICarBrandRepository>();
        repositoryMock
            .Setup(r => r.ExistsByNameAsync("Mazda", null))
            .ReturnsAsync(false);
        repositoryMock
            .Setup(r => r.AddCarBrandAsync(It.IsAny<Domain.CarBrand>()))
            .ReturnsAsync((Domain.CarBrand cb) =>
            {
                cb.Id = 1;
                return cb;
            });

        var service = new CarBrandService(repositoryMock.Object);
        var newBrand = new Domain.CarBrand { Name = "Mazda", Country = "Japan", Year = 1920 };

        var created = await service.CreateCarBrandAsync(newBrand);

        Assert.Equal(1, created.Id);
        repositoryMock.Verify(r => r.AddCarBrandAsync(newBrand), Times.Once);
    }

    [Fact]
    public async Task CreateCarBrandAsync_WithDuplicateName_ShouldThrowAndNotPersist()
    {
        var repositoryMock = new Mock<ICarBrandRepository>();
        repositoryMock
            .Setup(r => r.ExistsByNameAsync("Toyota", null))
            .ReturnsAsync(true);

        var service = new CarBrandService(repositoryMock.Object);
        var newBrand = new Domain.CarBrand { Name = "Toyota", Country = "Japan", Year = 1937 };

        await Assert.ThrowsAsync<CarBrandNameAlreadyExistsException>(() => service.CreateCarBrandAsync(newBrand));

        repositoryMock.Verify(r => r.AddCarBrandAsync(It.IsAny<Domain.CarBrand>()), Times.Never);
    }

    [Fact]
    public async Task UpdateCarBrandAsync_WithNameUnchanged_ShouldExcludeOwnIdFromUniquenessCheck()
    {
        var repositoryMock = new Mock<ICarBrandRepository>();
        repositoryMock
            .Setup(r => r.ExistsByNameAsync("Toyota", 1))
            .ReturnsAsync(false);
        var updated = new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1940 };
        repositoryMock
            .Setup(r => r.UpdateCarBrandAsync(1, It.IsAny<Domain.CarBrand>()))
            .ReturnsAsync(updated);

        var service = new CarBrandService(repositoryMock.Object);
        var data = new Domain.CarBrand { Name = "Toyota", Country = "Japan", Year = 1940 };

        var result = await service.UpdateCarBrandAsync(1, data);

        Assert.NotNull(result);
        Assert.Equal(1940, result!.Year);
    }

    [Fact]
    public async Task UpdateCarBrandAsync_WithNameTakenByAnotherBrand_ShouldThrowAndNotPersist()
    {
        var repositoryMock = new Mock<ICarBrandRepository>();
        repositoryMock
            .Setup(r => r.ExistsByNameAsync("Ford", 1))
            .ReturnsAsync(true);

        var service = new CarBrandService(repositoryMock.Object);
        var data = new Domain.CarBrand { Name = "Ford", Country = "Japan", Year = 1940 };

        await Assert.ThrowsAsync<CarBrandNameAlreadyExistsException>(() => service.UpdateCarBrandAsync(1, data));

        repositoryMock.Verify(r => r.UpdateCarBrandAsync(It.IsAny<int>(), It.IsAny<Domain.CarBrand>()), Times.Never);
    }

    [Fact]
    public async Task GetAllCarBrandsAsync_ShouldDelegateToRepository()
    {
        var pagedResult = new PagedResult<Domain.CarBrand>
        {
            Items = [new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1937 }],
            Page = 1,
            PageSize = 10,
            TotalCount = 1
        };

        var repositoryMock = new Mock<ICarBrandRepository>();
        repositoryMock
            .Setup(r => r.GetAllCarBrandsAsync(1, 10))
            .ReturnsAsync(pagedResult);

        var service = new CarBrandService(repositoryMock.Object);

        var result = await service.GetAllCarBrandsAsync(1, 10);

        Assert.Same(pagedResult, result);
    }

    [Fact]
    public async Task DeleteCarBrandAsync_ShouldDelegateToRepository()
    {
        var repositoryMock = new Mock<ICarBrandRepository>();
        repositoryMock
            .Setup(r => r.DeleteCarBrandAsync(1))
            .ReturnsAsync(true);

        var service = new CarBrandService(repositoryMock.Object);

        var result = await service.DeleteCarBrandAsync(1);

        Assert.True(result);
    }
}
