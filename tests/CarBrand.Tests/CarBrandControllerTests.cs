using CarBrand.Api.Controllers;
using CarBrand.Api.DTOs;
using CarBrand.Application;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CarBrand.Tests;

public class CarBrandControllerTests
{
    [Fact]
    public async Task GetAll_ShouldReturnOkWithPagedBrandList()
    {
        var waitedBrands = new List<Domain.CarBrand>
        {
            new() { Id = 1, Name = "Toyota", Country = "Japan", Year = 1937 },
            new() { Id = 2, Name = "Ford", Country = "USA", Year = 1903 },
            new() { Id = 3, Name = "Volkswagen", Country = "Germany", Year = 1937 },
        };

        var serviceMock = new Mock<ICarBrandService>();
        serviceMock
            .Setup(s => s.GetAllCarBrandsAsync(1, 10))
            .ReturnsAsync(new PagedResult<Domain.CarBrand>
            {
                Items = waitedBrands,
                Page = 1,
                PageSize = 10,
                TotalCount = 3
            });

        var controller = new CarBrandController(serviceMock.Object);

        var result = await controller.GetAll(new CarBrandQueryParameters { Page = 1, PageSize = 10 });

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<PagedResponse<CarBrandResponse>>(okResult.Value);
        Assert.Equal(3, response.Items.Count);
        Assert.Equal(3, response.TotalCount);
        Assert.Equal(1, response.TotalPages);
    }

    [Fact]
    public async Task GetAll_WithInvalidQueryParameters_ShouldReturnBadRequest()
    {
        var serviceMock = new Mock<ICarBrandService>();
        var controller = new CarBrandController(serviceMock.Object);
        controller.ModelState.AddModelError("PageSize", "The field PageSize must be between 1 and 100.");

        var result = await controller.GetAll(new CarBrandQueryParameters { Page = 1, PageSize = 0 });

        Assert.IsType<BadRequestObjectResult>(result.Result);
        serviceMock.Verify(s => s.GetAllCarBrandsAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetById_WhenBrandExists_ShouldReturnOk()
    {
        var brand = new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1937 };

        var serviceMock = new Mock<ICarBrandService>();
        serviceMock
            .Setup(s => s.GetCarBrandByIdAsync(1))
            .ReturnsAsync(brand);

        var controller = new CarBrandController(serviceMock.Object);

        var result = await controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedBrand = Assert.IsType<CarBrandResponse>(okResult.Value);
        Assert.Equal("Toyota", returnedBrand.Name);
    }

    [Fact]
    public async Task GetById_WhenBrandDoesNotExist_ShouldReturnNotFound()
    {
        var serviceMock = new Mock<ICarBrandService>();
        serviceMock
            .Setup(s => s.GetCarBrandByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Domain.CarBrand?)null);

        var controller = new CarBrandController(serviceMock.Object);

        var result = await controller.GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_WithValidData_ShouldReturnCreatedAtAction()
    {
        var request = new CreateCarBrandRequest
        {
            Name = "Honda",
            Country = "Japan",
            Year = 1948
        };

        var serviceMock = new Mock<ICarBrandService>();

        serviceMock
            .Setup(s => s.CreateCarBrandAsync(It.IsAny<Domain.CarBrand>()))
            .ReturnsAsync((Domain.CarBrand cb) =>
            {
                cb.Id = 4;
                return cb;
            });

        var controller = new CarBrandController(serviceMock.Object);

        var result = await controller.Create(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var brand = Assert.IsType<CarBrandResponse>(createdResult.Value);

        Assert.Equal("Honda", brand.Name);
        Assert.Equal(4, brand.Id);
        Assert.Equal(nameof(CarBrandController.GetById), createdResult.ActionName);

        serviceMock.Verify(s => s.CreateCarBrandAsync(It.IsAny<Domain.CarBrand>()), Times.Once);
    }

    [Fact]
    public async Task Create_WithInvalidData_ShouldReturnBadRequest()
    {
        var request = new CreateCarBrandRequest
        {
            Name = "",
            Country = "Japan",
            Year = 1948
        };

        var serviceMock = new Mock<ICarBrandService>();
        var controller = new CarBrandController(serviceMock.Object);
        controller.ModelState.AddModelError("Name", "The Name field is required.");

        var result = await controller.Create(request);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        serviceMock.Verify(s => s.CreateCarBrandAsync(It.IsAny<Domain.CarBrand>()), Times.Never);
    }

    [Fact]
    public async Task Update_WhenBrandExists_ShouldReturnOk()
    {
        var request = new UpdateCarBrandRequest { Name = "Toyota", Country = "Japan", Year = 1940 };
        var updated = new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1940 };

        var serviceMock = new Mock<ICarBrandService>();
        serviceMock
            .Setup(s => s.UpdateCarBrandAsync(1, It.IsAny<Domain.CarBrand>()))
            .ReturnsAsync(updated);

        var controller = new CarBrandController(serviceMock.Object);

        var result = await controller.Update(1, request);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var brand = Assert.IsType<CarBrandResponse>(okResult.Value);
        Assert.Equal(1940, brand.Year);
    }

    [Fact]
    public async Task Update_WhenBrandDoesNotExist_ShouldReturnNotFound()
    {
        var request = new UpdateCarBrandRequest { Name = "Toyota", Country = "Japan", Year = 1940 };

        var serviceMock = new Mock<ICarBrandService>();
        serviceMock
            .Setup(s => s.UpdateCarBrandAsync(It.IsAny<int>(), It.IsAny<Domain.CarBrand>()))
            .ReturnsAsync((Domain.CarBrand?)null);

        var controller = new CarBrandController(serviceMock.Object);

        var result = await controller.Update(99, request);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Delete_WhenBrandExists_ShouldReturnNoContent()
    {
        var serviceMock = new Mock<ICarBrandService>();
        serviceMock
            .Setup(s => s.DeleteCarBrandAsync(1))
            .ReturnsAsync(true);

        var controller = new CarBrandController(serviceMock.Object);

        var result = await controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_WhenBrandDoesNotExist_ShouldReturnNotFound()
    {
        var serviceMock = new Mock<ICarBrandService>();
        serviceMock
            .Setup(s => s.DeleteCarBrandAsync(It.IsAny<int>()))
            .ReturnsAsync(false);

        var controller = new CarBrandController(serviceMock.Object);

        var result = await controller.Delete(99);

        Assert.IsType<NotFoundResult>(result);
    }
}
