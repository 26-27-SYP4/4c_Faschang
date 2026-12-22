using System.Collections.Immutable;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Faschang.Api.Catalog;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Faschang.Tests.Catalog;

public class CatalogEndpointsTests
{
    private static WebApplicationFactory<Program> CreateFactory(bool enabled) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("DemoCatalog:Enabled", enabled.ToString()));

    private static async Task<JsonElement[]> GetCategoriesAsync(WebApplicationFactory<Program> factory)
    {
        using var client = factory.CreateClient(new() { AllowAutoRedirect = false });
        using var response = await client.GetAsync("/api/catalog");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("categories").EnumerateArray().ToArray();
    }

    [Fact]
    public async Task GetCatalogReturnsOrderedCategoriesAndOnlyActiveOptionsAsync()
    {
        using var factory = CreateFactory(true);
        var categories = await GetCategoriesAsync(factory);

        Assert.Collection(categories,
            body => AssertCategory(body, "body", "Grundkorpus", true, ("B1", "Korpus A"), ("B2", "Korpus B")),
            sides => AssertCategory(sides, "sides", "Seitenwände", false, ("S1", "Wand A"), ("S2", "Wand B")),
            roof => AssertCategory(roof, "roof", "Dach", true, ("D1", "Dach A"), ("D2", "Dach B")),
            extras => AssertCategory(extras, "extras", "Zubehör", false, ("Z1", "Zubehör A")));
    }

    private static void AssertCategory(JsonElement category, string id, string name, bool required,
        params (string Id, string Name)[] expectedOptions)
    {
        Assert.Equal(id, category.GetProperty("id").GetString());
        Assert.Equal(name, category.GetProperty("name").GetString());
        Assert.Equal(required, category.GetProperty("required").GetBoolean());
        var options = category.GetProperty("options").EnumerateArray().ToArray();
        Assert.Equal(expectedOptions.Length, options.Length);
        foreach (var (expected, option) in expectedOptions.Zip(options))
        {
            Assert.Equal(expected.Id, option.GetProperty("id").GetString());
            Assert.Equal(expected.Name, option.GetProperty("name").GetString());
            Assert.False(option.TryGetProperty("status", out _));
        }
    }

    [Fact]
    public async Task GetCatalogKeepsRoofWhenBothOptionsAreDisabledAsync()
    {
        using var factory = CreateFactory(true);
        var source = factory.Services.GetRequiredService<ICatalogSource>();
        var categories = source.Categories.Select(category => category.Id == "roof"
            ? category with
            {
                Options = [.. category.Options.Select(option => option with { Status = OptionStatus.Disabled })]
            }
            : category);
        using var modified = factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
                services.AddSingleton<ICatalogSource>(new TestSource([.. categories]))));

        var result = await GetCategoriesAsync(modified);

        Assert.Equal(4, result.Length);
        AssertCategory(result[2], "roof", "Dach", true);
    }

    [Fact]
    public async Task GetCatalogWithoutSourceReturnsServiceUnavailableAsync()
    {
        using var factory = CreateFactory(false);
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/api/catalog");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(503, problem.GetProperty("status").GetInt32());
        Assert.False(problem.TryGetProperty("categories", out _));
    }

    [Fact]
    public async Task OpenApiDescribesCatalogResponsesWithoutSourceAsync()
    {
        using var factory = CreateFactory(false);
        using var client = factory.CreateClient();
        var document = await client.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
        var operation = document.GetProperty("paths").GetProperty("/api/catalog").GetProperty("get");
        var responses = operation.GetProperty("responses");

        Assert.Equal("GetCatalog", operation.GetProperty("operationId").GetString());
        Assert.True(responses.GetProperty("200").GetProperty("content").TryGetProperty("application/json", out _));
        Assert.True(responses.GetProperty("503").GetProperty("content").TryGetProperty("application/problem+json", out _));
    }

    private record TestSource(ImmutableArray<CatalogCategory> Categories) : ICatalogSource;
}
