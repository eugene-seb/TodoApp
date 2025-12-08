using Application;
using Infrastructure;
using Infrastructure.Data;
using RestaurantReservation.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddInfrastructureLayer()
    .AddServiceDefaults()
    .AddApplicationLayer();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapDefaultEndpoints();

app.UseHttpsRedirection();

await app.MigrateSchemaAsync();

app.Run();