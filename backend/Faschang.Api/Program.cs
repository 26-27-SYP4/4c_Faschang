using Faschang.Api.Catalog;
using Faschang.Api.Catalog.Endpoints;
using Faschang.Api.Compatibility.Data;
using Faschang.Api.Compatibility.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

if (bool.TryParse(builder.Configuration["DemoCatalog:Enabled"], out var demoEnabled) && demoEnabled)
{
    builder.Services.AddSingleton<ICatalogSource, DemoCatalogSource>();
    builder.Services.AddSingleton(services => new CompatibilityRuleSet(
        services.GetRequiredService<ICatalogSource>(),
        DemoCompatibilityRules.Rules));
    builder.Services.AddSingleton<CompatibilityValidator>();
}

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Faschang API"));
}

app.MapCatalogEndpoints();

app.MapGet("/api/hello", () => new HelloResponse("Hello World 1"))
    .WithName("GetHello");

app.MapFallback((HttpContext context) =>
{
    if (context.Request.Path.StartsWithSegments("/api") ||
        Path.HasExtension(context.Request.Path.Value))
    {
        return Results.NotFound();
    }

    var webRoot = app.Environment.WebRootPath ??
        Path.Combine(app.Environment.ContentRootPath, "wwwroot");
    var indexPath = Path.Combine(webRoot, "index.html");

    return File.Exists(indexPath)
        ? Results.File(indexPath, "text/html")
        : Results.NotFound();
});

app.Run();

record HelloResponse(string Message);

// WebApplicationFactory benötigt Zugriff auf den Einstiegspunkt der API.
public partial class Program { }
