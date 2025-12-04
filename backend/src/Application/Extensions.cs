using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Application;

public static class Extensions
{
    public static IHostApplicationBuilder AddApplicationLayer(this IHostApplicationBuilder builder)
    {
        //builder.Services.AddAutoMapper(typeof(MappingProfiles).Assembly);
        
        return builder;
    }
}
