using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMealPlanner.Api.Data;
using SmartMealPlanner.Api.DTOs;
using SmartMealPlanner.Api.Models;

namespace SmartMealPlanner.Api.Controllers;

[ApiController]
[Route("api/feedback")]
public class FeedbackController : ControllerBase
{
    private readonly AppDbContext _context;

    public FeedbackController(AppDbContext context)
    {
        _context = context;
    }

    // GET /api/feedback
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MealFeedback>>> GetFeedback()
    {
        var feedback = await _context.MealFeedbacks
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        return Ok(feedback);
    }

    // POST /api/feedback
    [HttpPost]
    public async Task<ActionResult<MealFeedback>> CreateFeedback(FeedbackRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.DishName))
            return BadRequest("El nombre del plato es obligatorio.");

        var feedback = new MealFeedback
        {
            DishName = dto.DishName.Trim(),
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.MealFeedbacks.Add(feedback);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetFeedback), new { id = feedback.Id }, feedback);
    }
}
