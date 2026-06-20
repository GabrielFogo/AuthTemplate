using AuthTemplate.Api.Endpoints;
using AuthTemplate.Api.Extensions;
using AuthTemplate.CrossCutting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCrossCutting(builder.Configuration);

var app = builder.Build();

app.UseApiPipeline();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapApiEndpoints();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }))
    .WithTags("Health")
    .WithSummary("Health check.");

if (!app.Environment.IsEnvironment("Testing"))
{
    await app.Services.InitializeDatabaseAsync(applyMigrations: true);
}

await app.RunAsync();
