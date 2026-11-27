using System.Text.Json.Serialization;
using AmazonCreators.Net.Models.Common;
using AmazonCreators.Net.Models.Product;

namespace AmazonCreators.Net.Models.Responses;

public class ErrorMessage
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("details")]
    public string? Details { get; set; }
}

public class ItemsResult
{
    [JsonPropertyName("items")]
    public Item[]? Items { get; set; }
}

public class SearchResult
{
    [JsonPropertyName("items")]
    public Item[]? Items { get; set; }

    [JsonPropertyName("searchURL")]
    public string? SearchUrl { get; set; }

    [JsonPropertyName("totalResultCount")]
    public int TotalResultCount { get; set; }
}

public class VariationDimension
{
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("values")]
    public string[]? Values { get; set; }
}

public class VariationPriceSummary
{
    [JsonPropertyName("lowestPrice")]
    public Money? LowestPrice { get; set; }

    [JsonPropertyName("highestPrice")]
    public Money? HighestPrice { get; set; }
}

public class VariationSummary
{
    [JsonPropertyName("pageCount")]
    public int PageCount { get; set; }

    [JsonPropertyName("variationCount")]
    public int VariationCount { get; set; }

    [JsonPropertyName("price")]
    public VariationPriceSummary? Price { get; set; }

    [JsonPropertyName("variationDimensions")]
    public VariationDimension[]? VariationDimensions { get; set; }
}

public class VariationsResult
{
    [JsonPropertyName("items")]
    public Item[]? Items { get; set; }

    [JsonPropertyName("variationSummary")]
    public VariationSummary? VariationSummary { get; set; }
}

/// <summary>
/// Top-level response returned by Amazon Creators API endpoints (/getItems, /searchItems, and /getVariations).
/// </summary>
public class CreatorsApiResponse
{
    [JsonPropertyName("itemsResult")]
    public ItemsResult? ItemsResult { get; set; }

    [JsonPropertyName("searchResult")]
    public SearchResult? SearchResult { get; set; }

    [JsonPropertyName("variationsResult")]
    public VariationsResult? VariationsResult { get; set; }

    [JsonPropertyName("errors")]
    public ErrorMessage[]? Errors { get; set; }

    /// <summary>
    /// Gets all items returned either by /getItems, /searchItems, or /getVariations.
    /// </summary>
    [JsonIgnore]
    public IReadOnlyList<Item> Items =>
        ItemsResult?.Items ?? SearchResult?.Items ?? VariationsResult?.Items ?? Array.Empty<Item>();

    /// <summary>
    /// Returns the first item if any, otherwise null.
    /// </summary>
    [JsonIgnore]
    public Item? FirstItem => Items.Count > 0 ? Items[0] : null;

    /// <summary>
    /// True if there are no top-level errors and at least one item was found.
    /// </summary>
    [JsonIgnore]
    public bool IsSuccess =>
        (Errors == null || Errors.Length == 0) && Items.Count > 0;
}
