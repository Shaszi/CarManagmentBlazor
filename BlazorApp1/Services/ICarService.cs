using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public interface ICarService
    {
        Task<IEnumerable<Car>> GetAllCarsAsync();
        Task<Car?> GetCarByIdAsync(int id);
        Task<Car> CreateCarAsync(Car car);
        Task<bool> UpdateCarAsync(int id, Car car);
        Task<bool> DeleteCarAsync(int id);
        Task<IEnumerable<Car>> SearchCarsAsync(string? brand, int? yearFrom, decimal? maxPrice);
    }
}
