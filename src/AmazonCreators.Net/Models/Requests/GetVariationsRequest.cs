using System.Text.Json.Serialization;

namespace AmazonCreators.Net.Models.Requests;

/// <summary>
/// Request payload for the /catalog/v1/getVariations endpoint.
/// </summary>
public class GetVariationsRequest
{
    [JsonPropertyName("asin")]
    public string Asin { get; set; } = string.Empty;

    [JsonPropertyName("partnerTag")]
    public string? PartnerTag { get; set; }

    [JsonPropertyName("condition")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Condition { get; set; }

    [JsonPropertyName("variationCount")]
    public int VariationCount { get; set; } = 10;

    [JsonPropertyName("variationPage")]
    public int VariationPage { get; set; } = 1;

    [JsonPropertyName("resources")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string[]? Resources { get; set; }
}
