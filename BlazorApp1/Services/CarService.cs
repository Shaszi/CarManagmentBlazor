using BlazorApp1.Data;
using BlazorApp1.Hubs;
using BlazorApp1.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services
{
    public class CarService : ICarService
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        private readonly IHubContext<CarHub> _hub;

        // IDbContextFactory zamiast AppDbContext — każda operacja tworzy
        // własny DbContext i zamyka go po skończeniu (using).
        // Eliminuje błąd współbieżnego dostępu w Blazor Server + SignalR.
        public CarService(IDbContextFactory<AppDbContext> factory, IHubContext<CarHub> hub)
        {
            _factory = factory;
            _hub = hub;
        }

        public async Task<IEnumerable<Car>> GetAllCarsAsync()
        {
            using var ctx = await _factory.CreateDbContextAsync();
            return await ctx.Cars.ToListAsync();
        }

        public async Task<Car?> GetCarByIdAsync(int id)
        {
            using var ctx = await _factory.CreateDbContextAsync();
            return await ctx.Cars.FindAsync(id);
        }

        public async Task<Car> CreateCarAsync(Car car)
        {
            using var ctx = await _factory.CreateDbContextAsync();
            ctx.Cars.Add(car);
            await ctx.SaveChangesAsync();
            await _hub.Clients.All.SendAsync("CarsChanged", "add", $"{car.Brand} {car.Model}");
            return car;
        }

        public async Task<bool> UpdateCarAsync(int id, Car updatedCar)
        {
            using var ctx = await _factory.CreateDbContextAsync();
            var car = await ctx.Cars.FindAsync(id);
            if (car == null) return false;

            car.Brand       = updatedCar.Brand;
            car.Model       = updatedCar.Model;
            car.Year        = updatedCar.Year;
            car.Price       = updatedCar.Price;
            car.Mileage     = updatedCar.Mileage;
            car.Color       = updatedCar.Color;
            car.FuelType    = updatedCar.FuelType;
            car.Description = updatedCar.Description;

            await ctx.SaveChangesAsync();
            await _hub.Clients.All.SendAsync("CarsChanged", "update", $"{car.Brand} {car.Model}");
            return true;
        }

        public async Task<bool> DeleteCarAsync(int id)
        {
            using var ctx = await _factory.CreateDbContextAsync();
            var car = await ctx.Cars.FindAsync(id);
            if (car == null) return false;

            ctx.Cars.Remove(car);
            await ctx.SaveChangesAsync();
            await _hub.Clients.All.SendAsync("CarsChanged", "delete", $"{car.Brand} {car.Model}");
            return true;
        }

        public async Task<IEnumerable<Car>> SearchCarsAsync(string? brand, int? yearFrom, decimal? maxPrice)
        {
            using var ctx = await _factory.CreateDbContextAsync();
            var query = ctx.Cars.AsQueryable();

            if (!string.IsNullOrWhiteSpace(brand))
                query = query.Where(c => c.Brand.ToLower().Contains(brand.ToLower()));

            if (yearFrom.HasValue)
                query = query.Where(c => c.Year >= yearFrom.Value);

            if (maxPrice.HasValue)
                query = query.Where(c => c.Price <= maxPrice.Value);

            return await query.OrderBy(c => c.Brand).ThenBy(c => c.Model).ToListAsync();
        }
    }
}
