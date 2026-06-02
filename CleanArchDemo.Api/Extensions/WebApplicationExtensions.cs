using CleanArchDemo.Api.Endpoints;
using Scalar.AspNetCore;

namespace CleanArchDemo.Api.Extensions;

/// <summary>
/// Provides API pipeline configuration extensions.
/// </summary>
public static class WebApplicationExtensions
{
    /// <summary>
    /// Configures middleware and endpoint mappings.
    /// </summary>
    public static WebApplication UsePresentation(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        app.MapScalarApiReference(options =>
        {
            options.WithTitle("Clean Architecture Demo API");
            options.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
            options.WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json");
        });

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseOpenTelemetryPrometheusScrapingEndpoint("/metrics");

        app.MapHealthChecks("/health");
        app.MapHealthChecks("/health/live");

        app.MapAuthEndpoints();
        app.MapUserEndpoints();
        app.MapBuildingEndpoints();
        app.MapSystemEndpoints();

        return app;
    }
}
