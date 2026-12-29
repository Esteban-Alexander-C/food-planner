namespace SmartMealPlanner.Api.Models;

public class HouseholdMember
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    // Valores esperados: "Surplus" | "Deficit" | "Maintenance"
    public string Goal { get; set; } = "Maintenance";
    public string DietaryNotes { get; set; } = string.Empty;
}
