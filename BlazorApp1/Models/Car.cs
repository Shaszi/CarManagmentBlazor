using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models
{
    public class Car
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Marka jest wymagana")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Marka musi mieć od 2 do 50 znaków")]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model jest wymagany")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Model musi mieć od 1 do 50 znaków")]
        public string Model { get; set; } = string.Empty;

        [Range(1900, 2030, ErrorMessage = "Rok musi być między 1900 a 2030")]
        public int Year { get; set; }

        [Range(0, 10_000_000, ErrorMessage = "Cena musi być między 0 a 10 000 000 zł")]
        public decimal Price { get; set; }

        [Range(0, 2_000_000, ErrorMessage = "Przebieg musi być między 0 a 2 000 000 km")]
        public int Mileage { get; set; }

        [Required(ErrorMessage = "Kolor jest wymagany")]
        [StringLength(30, ErrorMessage = "Kolor może mieć maksymalnie 30 znaków")]
        public string Color { get; set; } = string.Empty;

        [Required(ErrorMessage = "Typ paliwa jest wymagany")]
        public string FuelType { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Opis może mieć maksymalnie 500 znaków")]
        public string? Description { get; set; }
    }
}
