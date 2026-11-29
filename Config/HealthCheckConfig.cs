using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ArquiteturaBaseApi.Config;

public static class HealthCheckConfig
{
    public static IServiceCollection AddHealthCheckConfig(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck<MongoHealthCheck>("mongodb");

        return services;
    }

    public static IEndpointRouteBuilder MapHealthCheckConfig(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";

                var response = new
                {
                    status = report.Status.ToString(),
                    components = report.Entries.Select(entry => new
                    {
                        name = entry.Key,
                        status = entry.Value.Status.ToString(),
                        description = entry.Value.Description,
                        duration = entry.Value.Duration,
                        exception = entry.Value.Exception?.Message
                    })
                };

                await context.Response.WriteAsJsonAsync(response);
            }
        });

        return endpoints;
    }
}
