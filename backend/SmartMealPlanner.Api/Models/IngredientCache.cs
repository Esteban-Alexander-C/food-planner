namespace SmartMealPlanner.Api.Models;

public class IngredientCache
{
    public int Id { get; set; }
    public string NormalizedName { get; set; } = string.Empty;
    public string BestSupermarket { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsManualOverride { get; set; } = false;
}
