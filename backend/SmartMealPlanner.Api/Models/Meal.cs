using System.Text.Json.Serialization;

namespace SmartMealPlanner.Api.Models;

public class Meal
{
    public int Id { get; set; }
    public int MealPlanId { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;   // ej: "Lunes"
    public string MealType { get; set; } = string.Empty;    // ej: "Comida" | "Cena"
    public string DishName { get; set; } = string.Empty;
    public string BaseDescription { get; set; } = string.Empty;
    public string PortionNotes { get; set; } = string.Empty; // Ajustes por objetivo de cada miembro

    // Evita bucles infinitos al convertir a JSON
    [JsonIgnore]
    public MealPlan? MealPlan { get; set; }
}
