using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarController : ControllerBase
    {
        private readonly ICarService _carService;

        // Dependency Injection — serwis wstrzykiwany przez konstruktor
        public CarController(ICarService carService)
        {
            _carService = carService;
        }

        // GET /api/car  (opcjonalne filtry: ?brand=BMW&yearFrom=2019&maxPrice=100000)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Car>>> GetAll(
            [FromQuery] string? brand,
            [FromQuery] int? yearFrom,
            [FromQuery] decimal? maxPrice)
        {
            var cars = await _carService.SearchCarsAsync(brand, yearFrom, maxPrice);
            return Ok(cars);
        }

        // GET /api/car/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Car>> GetById(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null) return NotFound(new { message = $"Samochód o id={id} nie istnieje" });
            return Ok(car);
        }

        // POST /api/car  — wymaga JWT
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Car>> Create([FromBody] Car car)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _carService.CreateCarAsync(car);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT /api/car/5  — wymaga JWT
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] Car car)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = await _carService.UpdateCarAsync(id, car);
            if (!success) return NotFound(new { message = $"Samochód o id={id} nie istnieje" });

            return NoContent();
        }

        // DELETE /api/car/5  — wymaga JWT
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _carService.DeleteCarAsync(id);
            if (!success) return NotFound(new { message = $"Samochód o id={id} nie istnieje" });

            return NoContent();
        }
    }
}
