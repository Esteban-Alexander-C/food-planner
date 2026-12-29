using System.Text.Json.Serialization;

namespace SmartMealPlanner.Api.DTOs;

// --- DTOs de nuestro endpoint (API_CONTRACT.md) ---

public class CompareBatchRequestDto
{
    public List<string> IngredientNames { get; set; } = new();
}

public class ManualPriceOverrideDto
{
    public decimal Price { get; set; }
    public string BestSupermarket { get; set; } = "Manual";
    public string Unit { get; set; } = string.Empty;
}

// --- DTOs para hablar con la API externa de Superfudis ---

public class SuperfudisRequest
{
    [JsonPropertyName("items")]
    public List<SuperfudisItemRequest> Items { get; set; } = new();

    [JsonPropertyName("retailers")]
    public List<string> Retailers { get; set; } = new()
    {
        "Mercadona", "Carrefour", "Dia", "Consum", "Eroski", "Alcampo"
    };

    [JsonPropertyName("include_delivery")]
    public bool IncludeDelivery { get; set; } = false;
}

public class SuperfudisItemRequest
{
    [JsonPropertyName("query")]
    public string Query { get; set; } = string.Empty;

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; } = 1;
}

public class SuperfudisResponse
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("items")]
    public List<SuperfudisItemResult> Items { get; set; } = new();

    [JsonPropertyName("superfudis_url")]
    public string? SuperfudisUrl { get; set; }
}

public class SuperfudisItemResult
{
    [JsonPropertyName("query")]
    public string Query { get; set; } = string.Empty;

    [JsonPropertyName("offers")]
    public List<SuperfudisOffer> Offers { get; set; } = new();
}

public class SuperfudisOffer
{
    [JsonPropertyName("retailer")]
    public string Retailer { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("price_eur")]
    public decimal PriceEur { get; set; }

    [JsonPropertyName("comparison_unit")]
    public string? ComparisonUnit { get; set; }
}
