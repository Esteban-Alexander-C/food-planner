namespace SmartMealPlanner.Api.DTOs;

public class FeedbackRequestDto
{
    public string DishName { get; set; } = string.Empty;
    // Valores esperados: "Like" | "Dislike" | "TooHard"
    public string Rating { get; set; } = "Like";
    public string Comment { get; set; } = string.Empty;
}
