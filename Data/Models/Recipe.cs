using System.ComponentModel.DataAnnotations;

namespace CulinaryBook.Data.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название рецепта обязательно")]
        [StringLength(100, ErrorMessage = "Название не должно превышать 100 символов")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Описание рецепта обязательно")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Инструкция приготовления обязательна")]
        public string Instructions { get; set; } = string.Empty;

        [Range(1, 1000, ErrorMessage = "Время приготовления от 1 до 1000 минут")]
        public int PreparationTime { get; set; } // в минутах

        [Range(1, 1000, ErrorMessage = "Время готовки от 1 до 1000 минут")]
        public int CookingTime { get; set; } // в минутах

        [Range(1, 50, ErrorMessage = "Количество порций от 1 до 50")]
        public int Servings { get; set; }

        public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Средне;
        public string? ImageUrl { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public List<Ingredient> Ingredients { get; set; } = new();
        public List<string> Categories { get; set; } = new();
        public List<string> Tags { get; set; } = new();
    }

    public enum DifficultyLevel
    {
        Легко,    // Было: Easy
        Средне,   // Было: Medium  
        Сложно    // Было: Hard
    }
}