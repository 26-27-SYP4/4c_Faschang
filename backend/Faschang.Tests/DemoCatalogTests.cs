using Faschang.Api.Catalog;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Faschang.Tests;

public class DemoCatalogTests
{
    private static WebApplicationFactory<Program> CreateFactory(string? enabled) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("DemoCatalog:Enabled", enabled));

    [Theory]
    [InlineData(null)]
    [InlineData("false")]
    [InlineData("invalid")]
    public void DemoRequiresExplicitActivation(string? enabled)
    {
        using var factory = CreateFactory(enabled);

        Assert.Null(factory.Services.GetService<ICatalogSource>());
    }

    [Fact]
    public void CategoriesHaveExpectedOrderNamesAndRequirements()
    {
        using var factory = CreateFactory("true");
        var catalog = factory.Services.GetRequiredService<ICatalogSource>();

        (string, string, bool)[] expected =
        [
            ("body", "Grundkorpus", true),
            ("sides", "Seitenwände", false),
            ("roof", "Dach", true),
            ("extras", "Zubehör", false)
        ];
        Assert.Equal(expected, catalog.Categories.Select(c => (c.Id, c.Name, c.Required)));
    }

    [Fact]
    public void OptionIdsAreGloballyUniqueAndBelongToTheirCategory()
    {
        using var factory = CreateFactory("true");
        var catalog = factory.Services.GetRequiredService<ICatalogSource>();
        var options = catalog.Categories.SelectMany(category =>
            category.Options.Select(option => (Category: category.Id, Option: option))).ToArray();

        Assert.Distinct(options.Select(item => item.Option.Id));
        (string, string, string, OptionStatus)[] expected =
        [
            ("body", "B1", "Korpus A", OptionStatus.Active),
            ("body", "B2", "Korpus B", OptionStatus.Active),
            ("body", "B3", "Korpus C", OptionStatus.Disabled),
            ("sides", "S1", "Wand A", OptionStatus.Active),
            ("sides", "S2", "Wand B", OptionStatus.Active),
            ("sides", "S3", "Wand C", OptionStatus.Archived),
            ("roof", "D1", "Dach A", OptionStatus.Active),
            ("roof", "D2", "Dach B", OptionStatus.Active),
            ("extras", "Z1", "Zubehör A", OptionStatus.Active)
        ];
        Assert.Equal(expected, options.Select(item =>
            (item.Category, item.Option.Id, item.Option.Name, item.Option.Status)));
    }
}
