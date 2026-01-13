
using Application;
using Infrastructure;
using Infrastructure.Data;
using API.Middleware;
using Api;


// Create the application builder
var builder = WebApplication.CreateBuilder(args);

// Add infrastructure, service defaults, and application layer
builder
    .AddInfrastructureLayer()
    .AddServiceDefaults()
    .AddApplicationLayer();

// Add rate limiting
builder.Services.AddBasicRateLimiting();

// Add controllers
builder.Services.AddControllers();

builder.Services.AddSwaggerDocumentation();

var app = builder.Build();

// Use custom exception handling middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Use rate limiting
app.UseRateLimiter();

// Enable Swagger UI in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable authentication and authorization
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

// Map endpoints and controllers
app.MapDefaultEndpoints(); // Mapping the routes of Service Default
app.MapControllers();

// Apply database migrations
await app.MigrateSchemaAsync();

// Seed all roles from UserRole enum at build time
using (var scope = app.Services.CreateScope())
{
    await Infrastructure.Extensions.SeedRolesAsync(scope.ServiceProvider);
}

app.Run();