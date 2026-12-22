namespace Faschang.Api.Catalog.DTOs;

public record CatalogResponse(CategoryResponse[] Categories)
{
    public static CatalogResponse FromSource(ICatalogSource source) =>
        new(source.Categories.Select(category => new CategoryResponse(
            category.Id,
            category.Name,
            category.Required,
            category.Options
                .Where(option => option.Status == OptionStatus.Active)
                .Select(option => new OptionResponse(option.Id, option.Name))
                .ToArray())).ToArray());
}

public record CategoryResponse(string Id, string Name, bool Required, OptionResponse[] Options);

public record OptionResponse(string Id, string Name);
