using CarBrand.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CarBrand.Tests;

public class CarBrandRepositoryTests
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAllCarBrandsAsync_ShouldReturnAllCarBrandsWhenPageSizeCoversThem()
    {
        using var context = CreateInMemoryContext();

        context.CarBrands.AddRange(
            new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1937 },
            new Domain.CarBrand { Id = 2, Name = "Ford", Country = "USA", Year = 1903 },
            new Domain.CarBrand { Id = 3, Name = "Volkswagen", Country = "Germany", Year = 1937 }
            );

        await context.SaveChangesAsync();

        var repository = new CarBrandRepository(context);

        var result = await repository.GetAllCarBrandsAsync(page: 1, pageSize: 10);

        Assert.Equal(3, result.Items.Count);
        Assert.Equal(3, result.TotalCount);
        Assert.Contains(result.Items, m => m.Name == "Toyota");
    }

    [Fact]
    public async Task GetAllCarBrandsAsync_ShouldReturnRequestedPageOnly()
    {
        using var context = CreateInMemoryContext();

        context.CarBrands.AddRange(
            new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1937 },
            new Domain.CarBrand { Id = 2, Name = "Ford", Country = "USA", Year = 1903 },
            new Domain.CarBrand { Id = 3, Name = "Volkswagen", Country = "Germany", Year = 1937 }
            );

        await context.SaveChangesAsync();

        var repository = new CarBrandRepository(context);

        var result = await repository.GetAllCarBrandsAsync(page: 2, pageSize: 2);

        Assert.Single(result.Items);
        Assert.Equal("Volkswagen", result.Items[0].Name);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
    }

    [Fact]
    public async Task AddCarBrandAsync_ShouldPersistNewCarBrand()
    {
        using var context = CreateInMemoryContext();
        var repository = new CarBrandRepository(context);
        var newBrand = new Domain.CarBrand { Name = "Mazda", Country = "Japan", Year = 1920 };

        var created = await repository.AddCarBrandAsync(newBrand);

        Assert.NotEqual(0, created.Id);
        var allBrands = await repository.GetAllCarBrandsAsync(page: 1, pageSize: 10);
        Assert.Contains(allBrands.Items, b => b.Name == "Mazda");
    }

    [Fact]
    public async Task GetCarBrandByIdAsync_WhenExists_ShouldReturnBrand()
    {
        using var context = CreateInMemoryContext();
        context.CarBrands.Add(new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1937 });
        await context.SaveChangesAsync();

        var repository = new CarBrandRepository(context);

        var result = await repository.GetCarBrandByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Toyota", result!.Name);
    }

    [Fact]
    public async Task GetCarBrandByIdAsync_WhenNotExists_ShouldReturnNull()
    {
        using var context = CreateInMemoryContext();
        var repository = new CarBrandRepository(context);

        var result = await repository.GetCarBrandByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateCarBrandAsync_WhenExists_ShouldPersistChanges()
    {
        using var context = CreateInMemoryContext();
        context.CarBrands.Add(new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1937 });
        await context.SaveChangesAsync();

        var repository = new CarBrandRepository(context);
        var updatedData = new Domain.CarBrand { Name = "Toyota", Country = "Japan", Year = 1940 };

        var result = await repository.UpdateCarBrandAsync(1, updatedData);

        Assert.NotNull(result);
        Assert.Equal(1940, result!.Year);

        var fromDb = await repository.GetCarBrandByIdAsync(1);
        Assert.Equal(1940, fromDb!.Year);
    }

    [Fact]
    public async Task UpdateCarBrandAsync_WhenNotExists_ShouldReturnNull()
    {
        using var context = CreateInMemoryContext();
        var repository = new CarBrandRepository(context);
        var updatedData = new Domain.CarBrand { Name = "Toyota", Country = "Japan", Year = 1940 };

        var result = await repository.UpdateCarBrandAsync(99, updatedData);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteCarBrandAsync_WhenExists_ShouldRemoveBrandAndReturnTrue()
    {
        using var context = CreateInMemoryContext();
        context.CarBrands.Add(new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1937 });
        await context.SaveChangesAsync();

        var repository = new CarBrandRepository(context);

        var result = await repository.DeleteCarBrandAsync(1);

        Assert.True(result);
        var fromDb = await repository.GetCarBrandByIdAsync(1);
        Assert.Null(fromDb);
    }

    [Fact]
    public async Task DeleteCarBrandAsync_WhenNotExists_ShouldReturnFalse()
    {
        using var context = CreateInMemoryContext();
        var repository = new CarBrandRepository(context);

        var result = await repository.DeleteCarBrandAsync(99);

        Assert.False(result);
    }

    [Fact]
    public async Task ExistsByNameAsync_WhenNameExists_ShouldReturnTrue_CaseInsensitive()
    {
        using var context = CreateInMemoryContext();
        context.CarBrands.Add(new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1937 });
        await context.SaveChangesAsync();

        var repository = new CarBrandRepository(context);

        var result = await repository.ExistsByNameAsync("TOYOTA");

        Assert.True(result);
    }

    [Fact]
    public async Task ExistsByNameAsync_WhenNameDoesNotExist_ShouldReturnFalse()
    {
        using var context = CreateInMemoryContext();
        var repository = new CarBrandRepository(context);

        var result = await repository.ExistsByNameAsync("Toyota");

        Assert.False(result);
    }

    [Fact]
    public async Task ExistsByNameAsync_WhenExcludingOwnId_ShouldReturnFalse()
    {
        using var context = CreateInMemoryContext();
        context.CarBrands.Add(new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1937 });
        await context.SaveChangesAsync();

        var repository = new CarBrandRepository(context);

        var result = await repository.ExistsByNameAsync("Toyota", excludingId: 1);

        Assert.False(result);
    }
}