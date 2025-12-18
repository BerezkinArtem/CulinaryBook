using System.ComponentModel.DataAnnotations;

namespace CulinaryBook.Data.Models
{
    public class Ingredient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название ингредиента обязательно")]
        [StringLength(50, ErrorMessage = "Название не более 50 символов")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Количество обязательно")]
        [Range(0.01, 1000, ErrorMessage = "Количество должно быть больше 0")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "Единица измерения обязательна")]
        public string Unit { get; set; } = string.Empty; // г, кг, мл, л, шт

        public string? Notes { get; set; }
    }
}