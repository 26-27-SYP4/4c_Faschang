var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Faschang API"));
}

app.MapGet("/api/hello", () => new HelloResponse("Hello World 1"))
    .WithName("GetHello");

app.Run();

record HelloResponse(string Message);
