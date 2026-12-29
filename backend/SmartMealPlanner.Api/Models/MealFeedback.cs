namespace SmartMealPlanner.Api.Models;

public class MealFeedback
{
    public int Id { get; set; }
    public string DishName { get; set; } = string.Empty;
    // Valores esperados: "Like" | "Dislike" | "TooHard"
    public string Rating { get; set; } = "Like";
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
