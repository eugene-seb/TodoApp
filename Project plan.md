## Plan: Production-Grade Todo App Template (ASP.NET Core 10, Angular 20, PostgreSQL, Aspire)

This plan details a reusable, clean-architecture Todo App template using ASP.NET Core 10 (Web API), Angular 20, PostgreSQL, and .NET Aspire for orchestration. It covers project structure, setup commands, package lists, orchestration, and best practices for a production-ready, extensible solution.

---

### 1. Project Structure

#### Backend (`/backend`) | `Domain → Application → Infrastructure → Api`

-   **/src**
    -   **/Domain**: Pure business logic
        -   `Entities/TaskTodo.cs`, `Entities/UserAccount.cs`, ...
        -   `Enums/`, `Exceptions/`
        -   `Interfaces/` (e.g., `IUserRepository.cs`)
    -   **/Application**: DTOs, validators, handlers, mapping, interfaces
        -   `DTOs/TaskTodoDtos/`, `DTOs/UserAccountDtos/`
        -   `Handlers/` (CQRS handlers)
        -   `Validators/`
        -   `MappingProfiles.cs`
        -   `Interfaces/IServices/`
    -   **/Infrastructure**: Data access, JWT, repositories, extensions
        -   `Data/AppDbContext.cs`, migrations
        -   `Repositories/`
        -   `Extensions.cs`
    -   **/Api**: Controllers, middleware, endpoints, config
        -   `Controllers/TaskTodoController.cs`, `Controllers/AuthenticationController.cs`
        -   `Middleware/ExceptionHandlingMiddleware.cs`, ...
        -   `Extensions.cs`, `Program.cs`, `appsettings.json`
        -   `Properties/launchSettings.json`
    -   **/ServiceDefaults**: OpenTelemetry, HealthCheck
-   **/tests**: Unit/integration tests

#### Frontend (`/frontend`)

-   **/src/app**
    -   **/features/taskTodos**: List, add/edit, service, models
    -   **/features/auth**: Login, register, service
    -   **/core**: Http client, interceptors, loading, error handler
    -   **/shared**: UI components, pipes, etc.
-   **/environments**: API URLs, config

#### AppHost (`/AppHost`)

-   **/AppHost**: Compose API, Angular, PostgreSQL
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
dotnet tool install -g Aspire.Cli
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
dotnet add AppHost package Aspire.Hosting.Javascript
```

#### 3.2 Dependencies in backend

```powershell
# In Infrastructure
dotnet add backend/src/Infrastructure package Aspire.Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add backend/src/Infrastructure package Microsoft.EntityFrameworkCore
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
dotnet add backend/src/Api package Microsoft.EntityFrameworkCore.Design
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
        "Audience": "",
        "AccessTokenLifetimeMinutes": 15,
        "RefreshTokenLifetimeDays": 7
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

#### Frontend

1. **Generate Angular app** with routing and standalone components.
2. **Create feature folders** for tasks and auth.
3. **Implement models, services, and components** for tasks and auth.
4. **Setup Angular Material** and core/shared modules.
5. **Add HTTP interceptors** for JWT and error handling.
6. **Configure environments** for API URLs.
7. **Run and test frontend**.

### Further Considerations

1. GitHub Actions CI/CD workflow
