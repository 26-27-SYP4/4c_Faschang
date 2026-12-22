using System.Collections.Immutable;
using Faschang.Api.Catalog;
using Faschang.Api.Compatibility.Models;
using Faschang.Api.Compatibility.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Faschang.Tests.Compatibility;

public class CompatibilityRuleSetTests
{
    [Fact]
    public void DemoLoadsBothDocumentedExclusionsAgainstTheCatalog()
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("DemoCatalog:Enabled", "true"));

        var ruleSet = factory.Services.GetRequiredService<CompatibilityRuleSet>();

        Assert.Equal<ExclusionRule>(
            [new("R1", "B1", "D2"), new("R2", "S1", "D2")],
            ruleSet.Rules);
    }

    [Fact]
    public void DemoRulesRequireExplicitActivation()
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("DemoCatalog:Enabled", "false"));

        Assert.Null(factory.Services.GetService<CompatibilityRuleSet>());
    }

    [Theory]
    [InlineData("unknown", "D2")]
    [InlineData("B1", "d2")]
    [InlineData("B3", "D2")]
    [InlineData("S3", "D2")]
    [InlineData("B1", "B1")]
    [InlineData("B1", "B2")]
    public void RejectsInvalidReferencesWhenLoading(string firstOptionId, string secondOptionId)
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            new CompatibilityRuleSet(new TestCatalogSource(), [new("R1", firstOptionId, secondOptionId)]));

        Assert.Contains("Regel 'R1'", exception.Message);
        Assert.Contains($"'{firstOptionId}' und '{secondOptionId}'", exception.Message);
    }

    [Fact]
    public void RejectsDuplicateRuleIds()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            new CompatibilityRuleSet(new TestCatalogSource(),
                [new("R1", "B1", "D2"), new("R1", "B2", "D2")]));

        Assert.Contains("doppelte Regel-ID 'R1'", exception.Message);
    }

    [Fact]
    public void LoadsAnEmptyRuleSet()
    {
        var ruleSet = new CompatibilityRuleSet(new TestCatalogSource(), []);

        Assert.Empty(ruleSet.Rules);
    }

    private sealed class TestCatalogSource : ICatalogSource
    {
        public ImmutableArray<CatalogCategory> Categories { get; } =
        [
            new("body", "Grundkorpus", true,
            [
                new("B1", "Korpus A", OptionStatus.Active),
                new("B2", "Korpus B", OptionStatus.Active),
                new("B3", "Korpus C", OptionStatus.Disabled)
            ]),
            new("sides", "Seitenwände", false, [new("S3", "Wand C", OptionStatus.Archived)]),
            new("roof", "Dach", true, [new("D2", "Dach B", OptionStatus.Active)])
        ];
    }
}
