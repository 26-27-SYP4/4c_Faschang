using System.Collections.Immutable;

namespace Faschang.Api.Catalog;

internal sealed class DemoCatalogSource : ICatalogSource
{
    // Die Auswahlprüfung muss auch deaktivierte und archivierte IDs erkennen können.
    public ImmutableArray<CatalogCategory> Categories { get; } =
    [
        new("body", "Grundkorpus", true,
        [
            new("B1", "Korpus A", OptionStatus.Active),
            new("B2", "Korpus B", OptionStatus.Active),
            new("B3", "Korpus C", OptionStatus.Disabled)
        ]),
        new("sides", "Seitenwände", false,
        [
            new("S1", "Wand A", OptionStatus.Active),
            new("S2", "Wand B", OptionStatus.Active),
            new("S3", "Wand C", OptionStatus.Archived)
        ]),
        new("roof", "Dach", true,
        [
            new("D1", "Dach A", OptionStatus.Active),
            new("D2", "Dach B", OptionStatus.Active)
        ]),
        new("extras", "Zubehör", false,
        [
            new("Z1", "Zubehör A", OptionStatus.Active)
        ])
    ];
}
