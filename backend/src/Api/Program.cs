using Application;
using Infrastructure;
using Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddInfrastructureLayer()
    .AddServiceDefaults()
    .AddApplicationLayer();

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseHttpsRedirection();

await app.MigrateSchemaAsync();

app.Run();