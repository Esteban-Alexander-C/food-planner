using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SmartMealPlanner.Api.DTOs;
using SmartMealPlanner.Api.Models;

namespace SmartMealPlanner.Api.Services;

public class GeminiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    public GeminiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Gemini:ApiKey"] ?? string.Empty;
            _model = configuration["Gemini:Model"] ?? "gemini-3.5-flash-lite";
    }

    public async Task<GeminiMealPlanOutput> GenerateWeeklyPlanAsync(
        List<HouseholdMember> members,
        List<MealFeedback> recentFeedback,
        int mealsPerDay)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new InvalidOperationException("Falta configurar Gemini:ApiKey en user-secrets.");

        var membersText = members.Count > 0
            ? string.Join("\n", members.Select(m => $"- {m.Name}: objetivo {m.Goal}. Notas: {m.DietaryNotes}"))
            : "- Usuario general: objetivo Maintenance.";

        var feedbackText = recentFeedback.Count > 0
            ? string.Join("\n", recentFeedback.Take(15).Select(f => $"- {f.DishName}: {f.Rating} ({f.Comment})"))
            : "- Sin valoraciones previas todavía.";

        var prompt = $$"""
Eres un nutricionista experto en planificación de menús para casas donde conviven personas con distintos objetivos.
Crea un menú semanal de lunes a domingo ({{mealsPerDay}} comidas al día: Comida y Cena si es 2).
Todos los platos deben tener una base común fácil de cocinar y especificar en "portionNotes" cómo ajustar las raciones para cada miembro.

Miembros de la casa:
{{membersText}}

Feedback reciente de platos (evita los marcados como Dislike o TooHard, prioriza estilos similares a Like):
{{feedbackText}}

REGLAS PARA "shoppingList":
- Agrupa ingredientes repetidos.
- Usa nombres claros y aptos para buscar en un comparador de supermercados españoles (ej: "pechuga de pollo fileteada", "arroz basmati", "huevos medianos", "brócoli").
- Devuelve UNICAMENTE un objeto JSON válido con esta estructura exacta:
{
  "meals": [
    {
      "dayOfWeek": "Lunes",
      "mealType": "Comida",
      "dishName": "Nombre del plato",
      "baseDescription": "Breve descripción de la base común",
      "portionNotes": "Cómo repartir o ajustar la ración para cada miembro"
    }
  ],
  "shoppingList": [
    {
      "name": "nombre del ingrediente",
      "quantityText": "cantidad aproximada (ej: 1 kg)"
    }
  ]
}
""";

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                responseMimeType = "application/json",
                temperature = 0.7
            }
        };

        var response = await _httpClient.PostAsJsonAsync(url, requestBody);
        if (!response.IsSuccessStatusCode)
        {
            var errorText = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Error al llamar a Gemini ({response.StatusCode}): {errorText}");
        }

        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var rawJson = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        if (string.IsNullOrWhiteSpace(rawJson))
            throw new InvalidOperationException("Gemini devolvió una respuesta vacía.");

        var planOutput = JsonSerializer.Deserialize<GeminiMealPlanOutput>(rawJson);
        return planOutput ?? throw new InvalidOperationException("No se pudo deserializar el menú generado por Gemini.");
    }
}
