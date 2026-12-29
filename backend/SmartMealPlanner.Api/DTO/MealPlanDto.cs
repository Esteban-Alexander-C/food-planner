using System.Text.Json.Serialization;

namespace SmartMealPlanner.Api.DTOs;

// Body opcional para POST /api/meal-plans/generate
public class GenerateMealPlanRequestDto
{
    public DateTime? WeekStartDate { get; set; }
    public int MealsPerDay { get; set; } = 2; // Comida y Cena por defecto
}

// Estructura JSON exacta que le pediremos a Gemini que nos devuelva
public class GeminiMealPlanOutput
{
    [JsonPropertyName("meals")]
    public List<GeminiMealItem> Meals { get; set; } = new();

    [JsonPropertyName("shoppingList")]
    public List<GeminiShoppingItem> ShoppingList { get; set; } = new();
}

public class GeminiMealItem
{
    [JsonPropertyName("dayOfWeek")]
    public string DayOfWeek { get; set; } = string.Empty;

    [JsonPropertyName("mealType")]
    public string MealType { get; set; } = string.Empty;

    [JsonPropertyName("dishName")]
    public string DishName { get; set; } = string.Empty;

    [JsonPropertyName("baseDescription")]
    public string BaseDescription { get; set; } = string.Empty;

    [JsonPropertyName("portionNotes")]
    public string PortionNotes { get; set; } = string.Empty;
}

public class GeminiShoppingItem
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("quantityText")]
    public string QuantityText { get; set; } = string.Empty;
}
