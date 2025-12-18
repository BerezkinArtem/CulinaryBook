using CulinaryBook.Data.Models;
using System.Collections.Concurrent;

namespace CulinaryBook.Data.Services
{
    public interface IRecipeService
    {
        List<Recipe> GetAllRecipes();
        Recipe? GetRecipeById(int id);
        void AddRecipe(Recipe recipe);
        void UpdateRecipe(Recipe recipe);
        void DeleteRecipe(int id);
        List<Recipe> SearchRecipesByIngredient(string ingredientName);
        List<Recipe> SearchRecipesByTitle(string title);
        List<Recipe> SearchRecipesByCategory(string category);
    }

    public class RecipeService : IRecipeService
    {
        private readonly ConcurrentDictionary<int, Recipe> _recipes = new();
        private int _nextId = 1;
        private int _nextIngredientId = 1;

        public RecipeService()
        {
            SeedData();
        }

        private void SeedData()
        {
            var recipe1 = new Recipe
            {
                Id = _nextId++,
                Title = "Спагетти Карбонара",
                Description = "Классическое итальянское блюдо с беконом и сыром",
                Instructions = "1. Отварить спагетти по инструкции\n2. Обжарить бекон\n3. Взбить яйца с пармезаном\n4. Смешать всё вместе",
                PreparationTime = 10,
                CookingTime = 15,
                Servings = 2,
                Difficulty = DifficultyLevel.Средне,
                Categories = new List<string> { "Паста", "Итальянская кухня", "Основное блюдо" },
                Tags = new List<string> { "быстро", "вкусно", "ужин" },
                Ingredients = new List<Ingredient>
                {
                    new() { Id = _nextIngredientId++, Name = "Спагетти", Quantity = 200, Unit = "г" },
                    new() { Id = _nextIngredientId++, Name = "Бекон", Quantity = 150, Unit = "г" },
                    new() { Id = _nextIngredientId++, Name = "Яйца", Quantity = 2, Unit = "шт" },
                    new() { Id = _nextIngredientId++, Name = "Пармезан", Quantity = 50, Unit = "г" },
                    new() { Id = _nextIngredientId++, Name = "Чеснок", Quantity = 2, Unit = "зубчик" }
                }
            };

            var recipe2 = new Recipe
            {
                Id = _nextId++,
                Title = "Омлет с сыром",
                Description = "Простой и быстрый завтрак",
                Instructions = "1. Взбить яйца с молоком\n2. Добавить соль и перец\n3. Вылить на сковороду\n4. Добавить сыр и жарить до готовности",
                PreparationTime = 5,
                CookingTime = 10,
                Servings = 1,
                Difficulty = DifficultyLevel.Легко,
                Categories = new List<string> { "Завтрак", "Быстро" },
                Tags = new List<string> { "завтрак", "просто", "быстро" },
                Ingredients = new List<Ingredient>
                {
                    new() { Id = _nextIngredientId++, Name = "Яйца", Quantity = 3, Unit = "шт" },
                    new() { Id = _nextIngredientId++, Name = "Молоко", Quantity = 50, Unit = "мл" },
                    new() { Id = _nextIngredientId++, Name = "Сыр", Quantity = 100, Unit = "г" },
                    new() { Id = _nextIngredientId++, Name = "Соль", Quantity = 1, Unit = "щепотка" }
                }
            };

            _recipes[recipe1.Id] = recipe1;
            _recipes[recipe2.Id] = recipe2;
        }

        public List<Recipe> GetAllRecipes()
        {
            return _recipes.Values.OrderBy(r => r.Title).ToList();
        }

        public Recipe? GetRecipeById(int id)
        {
            return _recipes.TryGetValue(id, out var recipe) ? recipe : null;
        }

        public void AddRecipe(Recipe recipe)
        {
            recipe.Id = _nextId++;
            recipe.CreatedDate = DateTime.Now;

            // Устанавливаем ID для ингредиентов
            foreach (var ingredient in recipe.Ingredients)
            {
                ingredient.Id = _nextIngredientId++;
            }

            _recipes[recipe.Id] = recipe;
        }

        public void UpdateRecipe(Recipe recipe)
        {
            if (_recipes.ContainsKey(recipe.Id))
            {
                _recipes[recipe.Id] = recipe;
            }
        }

        public void DeleteRecipe(int id)
        {
            _recipes.TryRemove(id, out _);
        }

        public List<Recipe> SearchRecipesByIngredient(string ingredientName)
        {
            if (string.IsNullOrWhiteSpace(ingredientName))
                return GetAllRecipes();

            return _recipes.Values
                .Where(r => r.Ingredients.Any(i =>
                    i.Name.Contains(ingredientName, StringComparison.OrdinalIgnoreCase)))
                .OrderBy(r => r.Title)
                .ToList();
        }

        public List<Recipe> SearchRecipesByTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return GetAllRecipes();

            return _recipes.Values
                .Where(r => r.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
                .OrderBy(r => r.Title)
                .ToList();
        }

        public List<Recipe> SearchRecipesByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return GetAllRecipes();

            return _recipes.Values
                .Where(r => r.Categories.Any(c =>
                    c.Contains(category, StringComparison.OrdinalIgnoreCase)))
                .OrderBy(r => r.Title)
                .ToList();
        }
    }
}