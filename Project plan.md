## Plan: Production-Grade Todo App Template (ASP.NET Core 10, Angular 20, PostgreSQL, Aspire)

This plan details a reusable, clean-architecture Todo App template using ASP.NET Core 10 (Web API), Angular 20, PostgreSQL, and .NET Aspire for orchestration. It covers project structure, setup commands, package lists, orchestration, and best practices for a production-ready, extensible solution.

---

### 1. Project Structure

#### Backend (`/backend`) | `Domain -> Application -> Infrastructure -> Api`

-   **/src**
    -   **/Domain**: Entities, interfaces (pure business logic)
        -   `Entities/TaskTodo.cs`, `Entities/User.cs`
        -   `Interfaces/IUserRepository.cs`, etc.
    -   **/Application**: DTOs, validators, handlers (vertical slices)
        -   `Features/TaskTodos/`
            -   `CreateTaskTodo.cs`, `GetTaskTodos.cs`, etc.
        -   `Features/Auth/`
            -   `Login.cs`, `Register.cs`, etc.
        -   `Common/` (DTOs, validators)
    -   **/Infrastructure**: EF Core, PostgreSQL, JWT, repositories
        -   `Persistence/`
            -   `AppDbContext.cs`, migrations
        -   `Auth/`
            -   `JwtService.cs`, `RefreshTokenStore.cs`
    -   **/Api**: Minimal API endpoints, grouped by feature
        -   `Features/TaskTodosEndpoints.cs`
        -   `Features/AuthEndpoints.cs`
        -   `Program.cs`, `appsettings.json`
        -   `Middlewares/` (error handling, problem details)
-   **/tests**: Unit/integration tests

#### Frontend (`/frontend`)

-   **/src/app**
    -   **/features/taskTodos**: List, add/edit, service, models
    -   **/features/auth**: Login, register, service
    -   **/core**: Http client, interceptors, loading, error handler
    -   **/shared**: UI components, pipes, etc.
-   **/environments**: API URLs, config

#### AppHost (`/AppHost`)

-   **/aspire.AppHost**: Compose API, Angular, PostgreSQL
-   **/docker**: Dockerfile

---

### 2. Project creation

#### Backend

```powershell
# Create solution and projects
dotnet new sln -n TodoApp
dotnet new classlib -n Domain -o backend/src/Domain
dotnet new classlib -n Application -o backend/src/Application
dotnet new classlib -n Infrastructure -o backend/src/Infrastructure
dotnet new webapi -n Api -o backend/src/Api
dotnet sln TodoApp.sln add backend/src/Domain backend/src/Application backend/src/Infrastructure backend/src/Api

# Reference projects
dotnet add backend/src/Application reference backend/src/Domain
dotnet add backend/src/Infrastructure reference backend/src/Application backend/src/Domain
dotnet add backend/src/Api reference backend/src/Application backend/src/Infrastructure backend/src/Domain
```

#### Frontend

```powershell
# Create Angular app
npm create @angular@20 frontend
```

#### AppHost

```powershell
# Create Aspire AppHost
dotnet new aspire-apphost -n AppHost
dotnet sln TodoApp.sln add Apphost
dotnet add AppHost reference backend/src/Api
```

---

### 3. Dependencies

#### 3.1 Dependencies in Apphost

```powershell
# Add PostgreSQL
dotnet add AppHost package Aspire.Hosting.PostgreSQL
dotnet add AppHost package Aspire.Hosting.Redis
```

#### 3.2 Dependencies in backend

```powershell
# In Infrastructure
dotnet add backend/src/Infrastructure package Aspire.Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add backend/src/Infrastructure package Microsoft.EntityFrameworkCore
dotnet add backend/src/Infrastructure package Microsoft.EntityFrameworkCore.Design
dotnet add backend/src/Infrastructure package Microsoft.AspNetCore.Identity
dotnet add backend/src/Infrastructure package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add backend/src/Infrastructure package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add backend/src/Infrastructure package Microsoft.Extensions.Configuration.UserSecrets
dotnet add backend/src/Infrastructure package Aspire.StackExchange.Redis.DistributedCaching

# In Application
dotnet add backend/src/Application package MediatR
dotnet add backend/src/Application package FluentValidation.AspNetCore
dotnet add backend/src/Application package AutoMapper.Extensions.Microsoft.DependencyInjection
dotnet add backend/src/Application package Microsoft.Extensions.Hosting.Abstractions
dotnet add backend/src/Application package System.IdentityModel.Tokens.Jwt

# In Api
dotnet add backend/src/Api package Swashbuckle.AspNetCore
dotnet add backend/src/Api package Asp.Versioning.Http
```

#### 3.3 Dependencies in frontend

```powershell
cd frontend
ng add @angular/material
npm install @angular/cdk @angular/forms @angular/router
npm install jwt-decode
npm install @ngx-translate/core @ngx-translate/http-loader
npm install rxjs
npm install @angular-eslint/builder @angular-eslint/eslint-plugin @angular-eslint/eslint-plugin-template @angular-eslint/template-parser --save-dev
```

---

### 4. Aspire AppHost Setup

-   **API Service**: Add as a project reference in Aspire.
-   **PostgreSQL**: Add as a resource in Aspire, with volume mapping for data persistence.
-   **Angular Frontend**: Add as a project or static site in Aspire.
-   **Environment Variables**:
    -   `ConnectionStrings__TodoAppDb`: PostgreSQL connection string
    -   `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`
-   **Secrets**: Use Aspire secrets.

set secret value:

```powershell
cd AppHost
# Generate the key
[Guid]::NewGuid().ToString()
# Save it to User Secrets
dotnet user-secrets set "Parameters:Jwt-Key" "d8a9b2c3-4e5f-6a7b-8c9d-0e1f2a3b4c5d"
```

```json
// Api's appsettings.json
{
    "ConnectionStrings": {
        "TodoAppDb": ""
    },
    "Jwt": {
        "Key": "",
        "Issuer": "",
        "Audience": ""
    }
}
```

---

### 5. Step-by-Step Implementation Guide

#### Backend

1. **Create the solution and projects** following the steps above.
2. **Define the domain layer**

-   Create entities (`TaskTodo`, `User`) and enums in `/Domain/Entities`.

3. **Define the infrastructure layer:**

-   Implement repositories, DbContext, and extension methods in `/Infrastructure`.

4. **Define the application layer:**

-   Add interfaces, DTOs, validators, mapping profiles.
-   Implement handlers

5. **Implement JWT authentication**

-   Add authentication logic in `/Infrastructure/Auth` and related extensions.

6. **Setup Controlllers**
7. **Add global error handling** in `/Api/Middlewares`.
8. **Configure Swagger** with JWT support.

-   Enable API documentation and authentication testing.

9. **Run migrations:**

```powershell
# Add EF Core migrations
dotnet tool install --global dotnet-ef
# Migration
dotnet ef migrations add InitialCreate --project backend/src/Infrastructure --startup-project backend/src/Api
dotnet ef database update --project backend/src/Infrastructure --startup-project backend/src/Api
```

10. **Test API**

---

#### Essential Backend Features

-   **CRUD Operations**
    -   Create: Add new todo items.
    -   Read: Get all todos, get by ID, get by filter.
    -   Update: Edit existing todos.
    -   Delete: Remove todos.
-   **Authentication & Authorization**
    -   User registration and login.
    -   Restrict access so users can only manage their own todos.
-   **Validation**
    -   Validate input data for all endpoints (e.g., required fields, valid dates).
-   **Error Handling**
    -   Consistent error responses for not found, validation errors, unauthorized, etc.
-   **Paging, Filtering, Sorting**
    -   Support for paging (page/size), filtering (by status, priority), and sorting (by date, etc.).
-   **Unit & Integration Testing**
    -   Tests for handlers, controllers, and repositories.
-   **OpenAPI/Swagger Documentation**
    -   Auto-generated API docs for easy testing and integration.
-   **DTOs and Mapping**
    -   Use DTOs for all API responses and requests to avoid exposing domain models directly.
-   **Logging**
    -   Log important actions and errors.
-   **Caching** (optional)
    -   Cache frequently accessed data for performance.
-   **Rate Limiting & Security**
    -   Protect API from abuse and common vulnerabilities.
-   **Deployment & CI/CD**
    -   Scripts or pipelines for building, testing, and deploying the app.

---

#### Frontend

1. **Generate Angular app** with routing and standalone components.
2. **Create feature folders** for tasks and auth.
3. **Implement models, services, and components** for tasks and auth.
4. **Setup Angular Material** and core/shared modules.
5. **Add HTTP interceptors** for JWT and error handling.
6. **Configure environments** for API URLs.
7. **Run and test frontend**.

#### AppHost

1. **Create Aspire AppHost**.
2. **Add API, Angular, and PostgreSQL** as services/resources.
3. **Configure environment variables and secrets**.
4. **Map PostgreSQL volume** for data persistence.
5. **Run Aspire AppHost** to start all services.

---

### 6. Best Practices

-   Use **feature folders** for vertical slices.
-   Apply **SOLID** and **DRY** principles.
-   Use **async/await** everywhere.
-   Add **unit/integration tests**.
-   Use **ESLint/Prettier** for Angular, **EditorConfig** for .NET.
-   Use **PascalCase** for C#, **camelCase** for TypeScript.
-   Store secrets securely (Aspire secrets, user-secrets).
-   Use **problem details** for error responses.

---

### 7. Optional Improvements

-   Add **Redis** for caching.
-   Integrate **Serilog** for logging.
-   Add **OpenTelemetry** for metrics/tracing.
-   Implement **health checks** endpoint.
-   Add **rate limiting** middleware.

---

### 8. Key File Examples

#### `appsettings.json` (API)

```json
{
    "ConnectionStrings": {
        "Default": "Host=localhost;Database=todoapp;Username=postgres;Password=yourpassword"
    },
    "Jwt": {
        "Key": "your-very-strong-secret",
        "Issuer": "TodoApp",
        "Audience": "TodoAppUsers",
        "AccessTokenLifetimeMinutes": 15,
        "RefreshTokenLifetimeDays": 7
    }
}
```

#### Sample Minimal API Endpoint (`TaskTodosEndpoints.cs`)

```csharp
app.MapPost("/api/tasktodos", async (CreateTaskTodoDto dto, IMediator mediator) =>
{
    var result = await mediator.Send(new CreateTaskTodo.Command(dto));
    return Results.Created($"/api/tasktodos/{result.Id}", result);
})
.RequireAuthorization();
```

#### PostgreSQL Table (EF Core Migration)

-   `TaskTodos`: id (PK), title, description, completed, createdAt, updatedAt, userId (FK)
-   `Users`: id (PK), username, passwordHash, refreshTokens

---

### 9. Full Sequence of Steps

1. Scaffold backend and frontend projects as above.
2. Add and configure all required packages.
3. Implement domain, application, infrastructure, and API layers.
4. Implement Angular features, services, and UI.
5. Configure Aspire AppHost with all services and environment variables.
6. Run migrations to set up the database.
7. Start Aspire AppHost to run all services.
8. Test end-to-end functionality.

---

### Further Considerations

1. GitHub Actions CI/CD workflow
