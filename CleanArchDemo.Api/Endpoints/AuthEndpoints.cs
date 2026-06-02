using CleanArchDemo.Application.Auth.DTOs;
using CleanArchDemo.Application.Auth.Services;
using CleanArchDemo.Application.Common.Validation;
using FluentValidation;

namespace CleanArchDemo.Api.Endpoints;

/// <summary>
/// Defines authentication endpoint mappings.
/// </summary>
public static class AuthEndpoints
{
    /// <summary>
    /// Maps authentication endpoints.
    /// </summary>
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/login", LoginAsync)
            .AllowAnonymous()
            .WithName("AuthLogin")
            .WithSummary("Authenticates a demo user and returns a JWT token.");

        return endpoints;
    }

    /// <summary>
    /// Handles login requests.
    /// </summary>
    private static async Task<IResult> LoginAsync(
        LoginRequest request,
        IAuthService authService,
        IValidator<LoginRequest> validator,
        CancellationToken cancellationToken)
    {
        var errors = await validator.ValidateToDictionaryAsync(request, cancellationToken);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var response = await authService.LoginAsync(request, cancellationToken);
        return response is null ? Results.Unauthorized() : Results.Ok(response);
    }
}
