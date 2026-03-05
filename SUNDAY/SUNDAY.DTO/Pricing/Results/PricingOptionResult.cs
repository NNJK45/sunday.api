using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Pricing.Results;

public class PricingOptionResult
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}
