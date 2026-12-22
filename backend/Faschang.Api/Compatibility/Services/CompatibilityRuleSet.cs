using System.Collections.Immutable;
using Faschang.Api.Catalog;
using Faschang.Api.Compatibility.Models;

namespace Faschang.Api.Compatibility.Services;

public sealed class CompatibilityRuleSet
{
    public CompatibilityRuleSet(ICatalogSource catalog, IEnumerable<ExclusionRule> rules)
    {
        var categoryByOptionId = catalog.Categories
            .SelectMany(category => category.Options
                .Where(option => option.Status == OptionStatus.Active)
                .Select(option => (OptionId: option.Id, CategoryId: category.Id)))
            .ToDictionary(option => option.OptionId, option => option.CategoryId, StringComparer.Ordinal);

        var ruleIds = new HashSet<string>(StringComparer.Ordinal);
        Rules = rules.ToImmutableArray();

        foreach (var rule in Rules)
        {
            if (string.IsNullOrWhiteSpace(rule.Id) || !ruleIds.Add(rule.Id))
            {
                throw new InvalidOperationException($"Ungültige oder doppelte Regel-ID '{rule.Id}'.");
            }

            if (!categoryByOptionId.TryGetValue(rule.FirstOptionId, out var firstCategoryId) ||
                !categoryByOptionId.TryGetValue(rule.SecondOptionId, out var secondCategoryId) ||
                firstCategoryId == secondCategoryId)
            {
                throw new InvalidOperationException(
                    $"Regel '{rule.Id}' muss zwei aktive Optionen aus unterschiedlichen Kategorien " +
                    $"referenzieren. Hinterlegt sind '{rule.FirstOptionId}' und '{rule.SecondOptionId}'.");
            }
        }
    }

    public ImmutableArray<ExclusionRule> Rules { get; }
}
