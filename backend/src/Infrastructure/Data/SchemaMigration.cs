using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.Data;

public static class SchemaMigration
{
    /// <summary>
    /// This function is meant to execute migrations at startup, updating the database if entities changed.
    /// </summary>
    /// <param name="app"></param>
    public static async Task MigrateSchemaAsync(this IHost app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TodoAppDbContext>();
        await dbContext.Database.MigrateAsync();
    }
}
