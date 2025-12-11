using Projects;

var builder = DistributedApplication.CreateBuilder(args);

// Database
var datatbase = builder.AddPostgres("postgres")
        .WithImageTag("17-alpine")
        .WithDataVolume()
        .WithPgAdmin(pgAdmin => pgAdmin.WithHostPort(5050))
        .AddDatabase("TodoAppDb");

// Cache
var redis = builder.AddRedis("redis");

// Define the secret parameter (looks for "Jwt__Key" in AppHost configuration)
var jwtKey = builder.AddParameter("Jwt-Key", secret: true);

// Add the backend to be orchestrated by Aspire
var backend = builder.AddProject<Api>("TodoApp-Api")
        .WithHealthCheck("/health")
        .WithReference(datatbase)
        .WaitFor(datatbase)
        .WithReference(redis)
        .WaitFor(redis)
        // Override the values define in appsetting.json of Api
        .WithEnvironment("ConnectionStrings__TodoAppDb", datatbase)
        .WithEnvironment("Jwt__Issuer", "TodoApp")
        .WithEnvironment("Jwt__Audience", "TodoAppUser")
        .WithEnvironment("Jwt__Key", jwtKey)
        .WithEnvironment("Jwt__AccessTokenLifetimeMinutes", "15")
        .WithEnvironment("Jwt__RefreshTokenLifetimeDays", "7");

// Add the frontend to be orchestrated by Aspire
builder.AddProject(name: "TodoApp-Frontend", projectPath: "../frontend")
        .WaitFor(backend);

builder.Build().Run();
