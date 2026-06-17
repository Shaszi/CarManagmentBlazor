using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Car> Cars => Set<Car>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>().Property(c => c.Price).HasPrecision(18, 2);

            // Dane startowe
            modelBuilder.Entity<Car>().HasData(
                new Car
                {
                    Id = 1, Brand = "Toyota", Model = "Corolla", Year = 2020,
                    Price = 75000m, Mileage = 45000, Color = "Biały",
                    FuelType = "Benzyna", Description = "Jeden właściciel, serwisowany w ASO"
                },
                new Car
                {
                    Id = 2, Brand = "BMW", Model = "3 Series", Year = 2019,
                    Price = 120000m, Mileage = 60000, Color = "Czarny",
                    FuelType = "Diesel", Description = "Pełne wyposażenie, skórzana tapicerka"
                },
                new Car
                {
                    Id = 3, Brand = "Volkswagen", Model = "Golf", Year = 2021,
                    Price = 89000m, Mileage = 30000, Color = "Srebrny",
                    FuelType = "Benzyna", Description = "Bezwypadkowy"
                },
                new Car
                {
                    Id = 4, Brand = "Audi", Model = "A4", Year = 2018,
                    Price = 98000m, Mileage = 95000, Color = "Grafitowy",
                    FuelType = "Diesel", Description = "Regularnie serwisowany"
                },
                new Car
                {
                    Id = 5, Brand = "Tesla", Model = "Model 3", Year = 2022,
                    Price = 210000m, Mileage = 15000, Color = "Czerwony",
                    FuelType = "Elektryczny", Description = "Long Range, Autopilot"
                }
            );
        }
    }
}
