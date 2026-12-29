using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMealPlanner.Api.Data;
using SmartMealPlanner.Api.DTOs;
using SmartMealPlanner.Api.Models;
using SmartMealPlanner.Api.Services;

namespace SmartMealPlanner.Api.Controllers;

[ApiController]
[Route("api/meal-plans")]
public class MealPlansController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly GeminiService _geminiService;

    public MealPlansController(AppDbContext context, GeminiService geminiService)
    {
        _context = context;
        _geminiService = geminiService;
    }

    // GET /api/meal-plans/latest
    [HttpGet("latest")]
    public async Task<ActionResult<MealPlan>> GetLatestPlan()
    {
        var latestPlan = await _context.MealPlans
            .Include(mp => mp.Meals)
            .Include(mp => mp.ShoppingListItems)
            .OrderByDescending(mp => mp.CreatedAt)
            .FirstOrDefaultAsync();

        if (latestPlan is null)
            return NotFound("Todavía no hay ningún menú semanal generado.");

        return Ok(latestPlan);
    }

    // POST /api/meal-plans/generate
    [HttpPost("generate")]
    public async Task<ActionResult<MealPlan>> GeneratePlan(GenerateMealPlanRequestDto? dto)
    {
        var members = await _context.HouseholdMembers.ToListAsync();
        var recentFeedback = await _context.MealFeedbacks
            .OrderByDescending(f => f.CreatedAt)
            .Take(15)
            .ToListAsync();

        var mealsPerDay = dto?.MealsPerDay is > 0 and <= 4 ? dto.MealsPerDay : 2;
        var weekStart = dto?.WeekStartDate ?? DateTime.UtcNow.Date;

        var aiResult = await _geminiService.GenerateWeeklyPlanAsync(members, recentFeedback, mealsPerDay);

        var mealPlan = new MealPlan
        {
            WeekStartDate = weekStart,
            CreatedAt = DateTime.UtcNow,
            Meals = aiResult.Meals.Select(m => new Meal
            {
                DayOfWeek = m.DayOfWeek,
                MealType = m.MealType,
                DishName = m.DishName,
                BaseDescription = m.BaseDescription,
                PortionNotes = m.PortionNotes
            }).ToList(),
            ShoppingListItems = aiResult.ShoppingList.Select(s => new ShoppingListItem
            {
                Name = s.Name,
                QuantityText = s.QuantityText,
                IsChecked = false
            }).ToList()
        };

        _context.MealPlans.Add(mealPlan);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetLatestPlan), new { id = mealPlan.Id }, mealPlan);
    }
}
