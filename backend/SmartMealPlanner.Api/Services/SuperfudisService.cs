using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using SmartMealPlanner.Api.Data;
using SmartMealPlanner.Api.DTOs;
using SmartMealPlanner.Api.Models;

namespace SmartMealPlanner.Api.Services;

public class SuperfudisService
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _context;
    private const string ApiUrl = "https://supercomparador-i9tw.onrender.com/api/v1/compare-basket";
    private const int CacheDays = 7;

    public SuperfudisService(HttpClient httpClient, AppDbContext context)
    {
        _httpClient = httpClient;
        _context = context;
    }

    public async Task<List<IngredientCache>> CompareBatchAsync(List<string> ingredientNames)
    {
        // 1. Normalizar (minúsculas y sin duplicados ni espacios extra)
        var normalizedNames = ingredientNames
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => n.Trim().ToLowerInvariant())
            .Distinct()
            .ToList();

        // 2. Buscar qué ingredientes ya tenemos en caché
        var existingCache = await _context.IngredientsCache
            .Where(c => normalizedNames.Contains(c.NormalizedName))
            .ToListAsync();

        var cutoffDate = DateTime.UtcNow.AddDays(-CacheDays);

        // 3. Filtrar los que NO existen o están caducados (y NO tienen override manual)
        var missingOrExpired = normalizedNames
            .Where(name =>
            {
                var cached = existingCache.FirstOrDefault(c => c.NormalizedName == name);
                if (cached is null) return true;
                if (cached.IsManualOverride) return false;
                return cached.LastUpdatedAt < cutoffDate;
            })
            .ToList();

        // Si todo está fresco en caché, ni llamamos a Superfudis
        if (missingOrExpired.Count == 0)
            return existingCache;

        // 4. Llamar a Superfudis únicamente con los que faltan o caducaron
        try
        {
            var requestBody = new SuperfudisRequest
            {
                Items = missingOrExpired
                    .Select(name => new SuperfudisItemRequest { Query = name, Quantity = 1 })
                    .ToList()
            };

            var response = await _httpClient.PostAsJsonAsync(ApiUrl, requestBody);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<SuperfudisResponse>();

                if (data?.Items is not null)
                {
                    foreach (var item in data.Items)
                    {
                        var bestOffer = item.Offers
                            .OrderBy(o => o.PriceEur)
                            .FirstOrDefault();

                        if (bestOffer is null) continue;

                        var key = item.Query.Trim().ToLowerInvariant();
                        var cached = existingCache.FirstOrDefault(c => c.NormalizedName == key);

                        if (cached is null)
                        {
                            cached = new IngredientCache
                            {
                                NormalizedName = key,
                                BestSupermarket = bestOffer.Retailer,
                                Price = bestOffer.PriceEur,
                                Unit = bestOffer.ComparisonUnit ?? "unidad",
                                LastUpdatedAt = DateTime.UtcNow,
                                IsManualOverride = false
                            };
                            _context.IngredientsCache.Add(cached);
                            existingCache.Add(cached);
                        }
                        else
                        {
                            cached.BestSupermarket = bestOffer.Retailer;
                            cached.Price = bestOffer.PriceEur;
                            cached.Unit = bestOffer.ComparisonUnit ?? "unidad";
                            cached.LastUpdatedAt = DateTime.UtcNow;
                        }
                    }

                    await _context.SaveChangesAsync();
                }
            }
            // Si devuelve 429 o error 5xx, no rompemos: aplicamos fallback devolviendo lo que ya teníamos
        }
        catch
        {
            // Fallback silencioso si la red falla o el servidor gratuito de Render hace timeout
        }

        return existingCache;
    }
}
