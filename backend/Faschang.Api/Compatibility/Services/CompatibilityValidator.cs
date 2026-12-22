using System.Collections.Immutable;
using Faschang.Api.Compatibility.Models;

namespace Faschang.Api.Compatibility.Services;

public sealed class CompatibilityValidator(CompatibilityRuleSet ruleSet)
{
    public bool TryValidate(IEnumerable<string?>? optionIds, out ImmutableArray<CompatibilityConflict> conflicts)
    {
        conflicts = [];
        if (optionIds is null)
        {
            return false;
        }

        var selectedIds = new HashSet<string>(StringComparer.Ordinal);
        var categoryIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var optionId in optionIds)
        {
            if (string.IsNullOrWhiteSpace(optionId) ||
                !ruleSet.CategoryByOptionId.TryGetValue(optionId, out var categoryId) ||
                !selectedIds.Add(optionId) ||
                !categoryIds.Add(categoryId))
            {
                return false;
            }
        }

        var matches = ImmutableArray.CreateBuilder<CompatibilityConflict>();
        foreach (var rule in ruleSet.Rules)
        {
            if (selectedIds.Contains(rule.FirstOptionId) && selectedIds.Contains(rule.SecondOptionId))
            {
                matches.Add(new(rule.Id, [rule.FirstOptionId, rule.SecondOptionId]));
            }
        }

        conflicts = matches.ToImmutable();
        return true;
    }
}
