using System.Collections.Immutable;

namespace Faschang.Api.Catalog;

public interface ICatalogSource
{
    ImmutableArray<CatalogCategory> Categories { get; }
}

public record CatalogCategory(
    string Id,
    string Name,
    bool Required,
    ImmutableArray<CatalogOption> Options);

public record CatalogOption(string Id, string Name, OptionStatus Status);

public enum OptionStatus
{
    Active,
    Disabled,
    Archived
}
