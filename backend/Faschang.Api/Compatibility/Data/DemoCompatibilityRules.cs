using System.Collections.Immutable;
using Faschang.Api.Compatibility.Models;

namespace Faschang.Api.Compatibility.Data;

internal static class DemoCompatibilityRules
{
    public static ImmutableArray<ExclusionRule> Rules { get; } =
    [
        new("R1", "B1", "D2"),
        new("R2", "S1", "D2")
    ];
}
