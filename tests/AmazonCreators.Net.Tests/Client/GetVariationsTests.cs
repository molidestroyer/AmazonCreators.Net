using System.Text.Json;
using AmazonCreators.Net.Configuration;
using AmazonCreators.Net.Constants;
using AmazonCreators.Net.Extensions;
using AmazonCreators.Net.Models.Requests;
using AmazonCreators.Net.Services;
using AmazonCreators.Net.Tests.Fakes;
using FluentAssertions;
using Xunit;

namespace AmazonCreators.Net.Tests.Client;

public class GetVariationsTests
{
    [Fact]
    public async Task GetVariationsAsync_Deserializes_Items_Attributes_And_Summary()
    {
        var handler = new FakeHttpMessageHandler();
        var client = CreateClient(handler);

        var result = await client.GetVariationsAsync("B0CKJ9CCBP", variationPage: 1, variationCount: 10);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.VariationsResult.Should().NotBeNull();
        result.VariationsResult!.VariationSummary.Should().NotBeNull();
        result.VariationsResult.VariationSummary!.PageCount.Should().Be(3);
        result.VariationsResult.VariationSummary.VariationCount.Should().Be(24);
        result.VariationsResult.VariationSummary.Price!.LowestPrice!.Amount.Should().Be(27.08m);
        result.VariationsResult.VariationSummary.Price.HighestPrice!.Amount.Should().Be(33.72m);
        result.VariationsResult.VariationSummary.VariationDimensions.Should().HaveCount(2);
        result.VariationsResult.VariationSummary.VariationDimensions![1].Values.Should().Contain("Black White Gold");

        result.Items.Should().HaveCount(2);
        result.Items[0].ParentAsin.Should().Be("B0FNN737B6");
        result.Items[0].GetVariationSize().Should().Be("44 EU");
        result.Items[0].GetVariationColor().Should().Be("Black White Gold");
        result.Items[0].GetPrimeBestListing()!.Price!.Money!.Amount.Should().Be(30.87m);
        result.Items[1].GetVariationSize().Should().Be("44.5 EU");
    }

    [Fact]
    public async Task GetVariationsAsync_Sends_Singular_VariationDimension_Resource_And_Expected_Payload()
    {
        var handler = new FakeHttpMessageHandler();
        var client = CreateClient(handler);
        var target = new AmazonMarketplaceTarget(AmazonMarketplace.Germany, "custom-de-21");

        await client.GetVariationsAsync(" B0CKJ9CCBP ", target, variationPage: 2, variationCount: 8);

        handler.GetVariationsCallCount.Should().Be(1);
        var apiCall = handler.CapturedCalls.Single(c => c.Url.EndsWith("/getVariations"));
        apiCall.MarketplaceHeader.Should().Be("www.amazon.de");

        using var doc = JsonDocument.Parse(apiCall.Body!);
        var root = doc.RootElement;
        root.GetProperty("asin").GetString().Should().Be("B0CKJ9CCBP");
        root.GetProperty("partnerTag").GetString().Should().Be("custom-de-21");
        root.GetProperty("condition").GetString().Should().Be("New");
        root.GetProperty("variationPage").GetInt32().Should().Be(2);
        root.GetProperty("variationCount").GetInt32().Should().Be(8);

        var resources = root.GetProperty("resources").EnumerateArray().Select(e => e.GetString()).ToList();
        resources.Should().Contain("variationSummary.variationDimension");
        resources.Should().NotContain("variationSummary.variationDimensions");
    }

    [Fact]
    public async Task GetVariationsAsync_Clamps_VariationCount_And_VariationPage()
    {
        var handler = new FakeHttpMessageHandler();
        var client = CreateClient(handler);

        await client.GetVariationsAsync("B0CKJ9CCBP", variationPage: 0, variationCount: 50);

        var apiCall = handler.CapturedCalls.Single(c => c.Url.EndsWith("/getVariations"));
        using var doc = JsonDocument.Parse(apiCall.Body!);
        doc.RootElement.GetProperty("variationPage").GetInt32().Should().Be(1);
        doc.RootElement.GetProperty("variationCount").GetInt32().Should().Be(10);
    }

    [Fact]
    public async Task GetVariationsAsync_Throws_On_Empty_Asin()
    {
        var handler = new FakeHttpMessageHandler();
        var client = CreateClient(handler);

        var act = () => client.GetVariationsAsync("   ");
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public void GetVariationAttribute_Handles_Exact_And_Fallback_Names()
    {
        var handler = new FakeHttpMessageHandler();
        var response = JsonSerializer.Deserialize<Models.Responses.CreatorsApiResponse>(
            """
            {
              "variationsResult": {
                "items": [
                  {
                    "asin": "B001",
                    "variationAttributes": [
                      { "name": "Size", "value": " M " },
                      { "name": "Colour", "value": " Navy " }
                    ]
                  }
                ]
              }
            }
            """,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

        response.FirstItem.GetVariationSize().Should().Be("M");
        response.FirstItem.GetVariationColor().Should().Be("Navy");
        response.FirstItem.GetVariationAttribute("style").Should().BeNull();
    }

    private static AmazonCreatorsClient CreateClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler);
        var options = new AmazonCreatorsOptions
        {
            ClientId = "test-client-id",
            ClientSecret = "test-client-secret",
            CredentialVersion = "3.2",
            Marketplace = AmazonMarketplace.Spain,
            PartnerTag = "testtag-21",
            EnableResponseCaching = false
        };

        return new AmazonCreatorsClient(httpClient, options);
    }
}
