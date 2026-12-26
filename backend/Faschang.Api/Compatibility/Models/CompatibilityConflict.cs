using System.Collections.Immutable;

namespace Faschang.Api.Compatibility.Models;

public sealed record CompatibilityConflict(string RuleId, ImmutableArray<string> OptionIds);
