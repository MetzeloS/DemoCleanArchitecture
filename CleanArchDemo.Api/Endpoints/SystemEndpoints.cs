namespace CleanArchDemo.Api.Endpoints;

/// <summary>
/// Defines system endpoint mappings.
/// </summary>
public static class SystemEndpoints
{
    /// <summary>
    /// Maps informational system endpoints.
    /// </summary>
    public static IEndpointRouteBuilder MapSystemEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/system").WithTags("System");

        group.MapGet("/info", GetInfo)
            .AllowAnonymous()
            .WithName("GetSystemInfo")
            .WithSummary("Gets basic API information.");

        group.MapGet("/metrics-info", GetMetricsInfo)
            .AllowAnonymous()
            .WithName("GetMetricsInfo")
            .WithSummary("Gets metrics endpoint information.");

        return endpoints;
    }

    /// <summary>
    /// Returns application information.
    /// </summary>
    private static IResult GetInfo()
    {
        var response = new
        {
            Name = "Clean Architecture Demo API",
            Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown",
            UtcNow = DateTime.UtcNow
        };

        return Results.Ok(response);
    }

    /// <summary>
    /// Returns available metrics endpoint details.
    /// </summary>
    private static IResult GetMetricsInfo()
    {
        return Results.Ok(new
        {
            PrometheusEndpoint = "/metrics",
            HealthEndpoint = "/health",
            LiveEndpoint = "/health/live"
        });
    }
}
