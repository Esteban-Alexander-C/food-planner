using Microsoft.AspNetCore.Mvc;
using SmartMealPlanner.Api.Data;
using SmartMealPlanner.Api.DTOs;
using SmartMealPlanner.Api.Models;
using SmartMealPlanner.Api.Services;

namespace SmartMealPlanner.Api.Controllers;

[ApiController]
[Route("api/prices")]
public class PricesController : ControllerBase
{
    private readonly SuperfudisService _superfudisService;
    private readonly AppDbContext _context;

    public PricesController(SuperfudisService superfudisService, AppDbContext context)
    {
        _superfudisService = superfudisService;
        _context = context;
    }

    // POST /api/prices/compare-batch
    [HttpPost("compare-batch")]
    public async Task<ActionResult<List<IngredientCache>>> CompareBatch(CompareBatchRequestDto dto)
    {
        if (dto.IngredientNames is null || dto.IngredientNames.Count == 0)
            return BadRequest("Debes enviar al menos un ingrediente.");

        if (dto.IngredientNames.Count > 10)
            return BadRequest("Máximo 10 ingredientes por petición para respetar los límites de Superfudis.");

        var results = await _superfudisService.CompareBatchAsync(dto.IngredientNames);
        return Ok(results);
    }

    // PUT /api/prices/{ingredientCacheId}/manual
    [HttpPut("{ingredientCacheId}/manual")]
    public async Task<IActionResult> UpdateManualPrice(int ingredientCacheId, ManualPriceOverrideDto dto)
    {
        var cached = await _context.IngredientsCache.FindAsync(ingredientCacheId);
        if (cached is null)
            return NotFound();

        cached.Price = dto.Price;
        cached.BestSupermarket = dto.BestSupermarket;
        cached.Unit = dto.Unit;
        cached.IsManualOverride = true;
        cached.LastUpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(cached);
    }
}
