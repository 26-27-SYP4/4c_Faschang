using Faschang.Api.Catalog;
using Faschang.Api.Compatibility.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Faschang.Tests.Compatibility;

public class CompatibilityValidatorTests
{
    [Theory]
    [InlineData(new[] { "B1", "S1", "D1", "Z1" }, new string[0])]
    [InlineData(new[] { "B1", "S1", "D2", "Z1" }, new[] { "R1", "R2" })]
    [InlineData(new[] { "B2", "S1", "D2", "Z1" }, new[] { "R2" })]
    [InlineData(new[] { "B2", "D2", "Z1" }, new string[0])]
    [InlineData(new[] { "B2", "D2" }, new string[0])]
    [InlineData(new[] { "D2", "B1" }, new[] { "R1" })]
    [InlineData(new[] { "Z1", "D2", "S1", "B1" }, new[] { "R1", "R2" })]
    [InlineData(new[] { "Z1" }, new string[0])]
    [InlineData(new string[0], new string[0])]
    public void FindConflicts(string[] optionIds, string[] ruleIds)
    {
        using var factory = CreateFactory();
        var validator = factory.Services.GetRequiredService<CompatibilityValidator>();

        Assert.True(validator.TryValidate(optionIds, out var conflicts));

        Assert.Equal(ruleIds.Order(), conflicts.Select(conflict => conflict.RuleId).Order());
        foreach (var conflict in conflicts)
        {
            string[] expectedIds = conflict.RuleId == "R1" ? ["B1", "D2"] : ["D2", "S1"];
            Assert.Equal(expectedIds, conflict.OptionIds.Order());
        }
    }

    public static TheoryData<string?[]?> InvalidSelections => new()
    {
        (string?[]?)null,
        new string?[] { null },
        new[] { "" },
        new[] { " " },
        new[] { "UNKNOWN" },
        new[] { "b1" },
        new[] { "B3" },
        new[] { "S3" },
        new[] { "B1", "B1" },
        new[] { "B1", "B2" },
        new[] { "B1", "D2", "UNKNOWN" }
    };

    [Theory]
    [MemberData(nameof(InvalidSelections))]
    public void RejectInvalidSelection(string?[]? optionIds)
    {
        using var factory = CreateFactory();
        var validator = factory.Services.GetRequiredService<CompatibilityValidator>();

        Assert.False(validator.TryValidate(optionIds, out var conflicts));
        Assert.Empty(conflicts);
    }

    [Fact]
    public void ValidateWithoutRules()
    {
        using var factory = CreateFactory();
        var catalog = factory.Services.GetRequiredService<ICatalogSource>();
        var validator = new CompatibilityValidator(new CompatibilityRuleSet(catalog, []));

        Assert.True(validator.TryValidate(["B1", "D2"], out var conflicts));
        Assert.Empty(conflicts);
        Assert.False(validator.TryValidate(["B1", "B2"], out conflicts));
        Assert.Empty(conflicts);
    }

    private static WebApplicationFactory<Program> CreateFactory() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("DemoCatalog:Enabled", "true"));
}
