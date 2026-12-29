namespace SmartMealPlanner.Api.DTOs;

public class MemberRequestDto
{
    public string Name { get; set; } = string.Empty;
    // Valores esperados: "Surplus" | "Deficit" | "Maintenance"
    public string Goal { get; set; } = "Maintenance";
    public string DietaryNotes { get; set; } = string.Empty;
}
