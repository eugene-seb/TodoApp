using Microsoft.Extensions.Hosting;

namespace Infrastructure;

public static class Extensions
{
    public static IHostApplicationBuilder AddInfrastructureLayer(this IHostApplicationBuilder builder)
    {
        //builder.AddNpgsqlDbContext<TodoAppDbContext>("TodoAppDb");

        builder.AddRedisDistributedCache("redis");

        return builder;
    }
}
