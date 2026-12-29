using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMealPlanner.Api.Data;

namespace SmartMealPlanner.Api.Controllers;

[ApiController]
[Route("api/shopping-list")]
public class ShoppingListController : ControllerBase
{
    private readonly AppDbContext _context;

    public ShoppingListController(AppDbContext context)
    {
        _context = context;
    }

    // GET /api/shopping-list/{mealPlanId}
    [HttpGet("{mealPlanId}")]
    public async Task<IActionResult> GetShoppingList(int mealPlanId)
    {
        var items = await _context.ShoppingListItems
            .Where(i => i.MealPlanId == mealPlanId)
            .ToListAsync();

        if (items.Count == 0)
            return Ok(new List<object>());

        var normalizedNames = items
            .Select(i => i.Name.Trim().ToLowerInvariant())
            .Distinct()
            .ToList();

        var cachedPrices = await _context.IngredientsCache
            .Where(c => normalizedNames.Contains(c.NormalizedName))
            .ToListAsync();

        var result = items.Select(item =>
        {
            var key = item.Name.Trim().ToLowerInvariant();
            var priceInfo = cachedPrices.FirstOrDefault(c => c.NormalizedName == key);

            return new
            {
                item.Id,
                item.MealPlanId,
                item.Name,
                item.QuantityText,
                item.IsChecked,
                cachedPrice = priceInfo is null ? null : new
                {
                    priceInfo.Id,
                    priceInfo.BestSupermarket,
                    priceInfo.Price,
                    priceInfo.Unit,
                    priceInfo.IsManualOverride,
                    priceInfo.LastUpdatedAt
                }
            };
        });

        return Ok(result);
    }

    // PATCH /api/shopping-list/items/{id}/toggle
    [HttpPatch("items/{id}/toggle")]
    public async Task<IActionResult> ToggleItem(int id)
    {
        var item = await _context.ShoppingListItems.FindAsync(id);
        if (item is null)
            return NotFound();

        item.IsChecked = !item.IsChecked;
        await _context.SaveChangesAsync();

        return Ok(item);
    }
}
