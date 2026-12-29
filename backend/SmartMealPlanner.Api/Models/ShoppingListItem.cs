using System.Text.Json.Serialization;

namespace SmartMealPlanner.Api.Models;

public class ShoppingListItem
{
    public int Id { get; set; }
    public int MealPlanId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string QuantityText { get; set; } = string.Empty; // ej: "500 g", "1 paquete"
    public bool IsChecked { get; set; } = false;

    [JsonIgnore]
    public MealPlan? MealPlan { get; set; }
}
