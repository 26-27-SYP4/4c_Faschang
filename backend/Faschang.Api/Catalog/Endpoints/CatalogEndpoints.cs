using Faschang.Api.Catalog.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Faschang.Api.Catalog.Endpoints;

public static class CatalogEndpoints
{
    public static void MapCatalogEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/catalog", GetCatalog)
            .AllowAnonymous()
            .WithName("GetCatalog")
            .WithSummary("Alle Kategorien mit ihren aktiven Optionen abrufen")
            .WithDescription("Kategorien ohne aktive Optionen bleiben erhalten. Ohne Katalogquelle antwortet die API mit HTTP 503.")
            .Produces<CatalogResponse>()
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
    }

    private static IResult GetCatalog([FromServices] ICatalogSource? source)
    {
        if (source is null)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Katalog derzeit nicht verfügbar");
        }

        return Results.Ok(CatalogResponse.FromSource(source));
    }
}
