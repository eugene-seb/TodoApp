using Application;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.AddInfrastructureLayer();
builder.AddServiceDefaults();
builder.AddApplicationLayer();

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseHttpsRedirection();

//await app.MigrateDbAsync();

app.Run();