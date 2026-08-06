using Microsoft.EntityFrameworkCore;

namespace CarBrand.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Domain.CarBrand> CarBrands => Set<Domain.CarBrand>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.CarBrand>(entity =>
        {
            entity.ToTable("CarBrand");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Country).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Year).IsRequired();
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<Domain.CarBrand>().HasData(
            new Domain.CarBrand { Id = 1, Name = "Toyota", Country = "Japan", Year = 1937 },
            new Domain.CarBrand { Id = 2, Name = "Ford", Country = "USA", Year = 1903 },
            new Domain.CarBrand { Id = 3, Name = "Volkswagen", Country = "Germany", Year = 1937 }
        );
        
    }
}