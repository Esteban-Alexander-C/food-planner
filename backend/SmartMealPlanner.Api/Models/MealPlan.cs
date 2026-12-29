namespace SmartMealPlanner.Api.Models;

public class MealPlan
{
    public int Id { get; set; }
    public DateTime WeekStartDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relaciones 1 a N
    public List<Meal> Meals { get; set; } = new();
    public List<ShoppingListItem> ShoppingListItems { get; set; } = new();
}
