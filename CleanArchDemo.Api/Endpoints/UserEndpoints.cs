using CleanArchDemo.Application.Common.Validation;
using CleanArchDemo.Application.Users.DTOs;
using CleanArchDemo.Application.Users.Services;
using FluentValidation;

namespace CleanArchDemo.Api.Endpoints;

/// <summary>
/// Defines user endpoint mappings.
/// </summary>
public static class UserEndpoints
{
    /// <summary>
    /// Maps user CRUD endpoints.
    /// </summary>
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/api/users")
            .WithTags("Users")
            .RequireAuthorization();

        group.MapGet(string.Empty, GetUsersAsync)
            .WithName("GetUsers")
            .WithSummary("Gets paged users with optional filters.");

        group.MapGet("/{id:int}", GetUserByIdAsync)
            .WithName("GetUserById")
            .WithSummary("Gets a user by identifier.");

        group.MapPost(string.Empty, CreateUserAsync)
            .WithName("CreateUser")
            .WithSummary("Creates a user.");

        group.MapPut("/{id:int}", UpdateUserAsync)
            .WithName("UpdateUser")
            .WithSummary("Updates a user.");

        group.MapDelete("/{id:int}", DeleteUserAsync)
            .WithName("DeleteUser")
            .WithSummary("Deletes a user.");

        return endpoints;
    }

    /// <summary>
    /// Handles user list requests.
    /// </summary>
    private static async Task<IResult> GetUsersAsync(
        [AsParameters] GetUsersRequest request,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetPagedAsync(request, cancellationToken);
        return Results.Ok(result);
    }

    /// <summary>
    /// Handles user retrieval by identifier.
    /// </summary>
    private static async Task<IResult> GetUserByIdAsync(
        int id,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetByIdAsync(id, cancellationToken);
        return result is null ? Results.NotFound() : Results.Ok(result);
    }

    /// <summary>
    /// Handles user creation.
    /// </summary>
    private static async Task<IResult> CreateUserAsync(
        CreateUserRequest request,
        IUserService userService,
        IValidator<CreateUserRequest> validator,
        CancellationToken cancellationToken)
    {
        var errors = await validator.ValidateToDictionaryAsync(request, cancellationToken);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        try
        {
            var result = await userService.CreateAsync(request, cancellationToken);
            return Results.Created($"/api/users/{result.Id}", result);
        }
        catch (InvalidOperationException exception)
        {
            return Results.BadRequest(new { error = exception.Message });
        }
    }

    /// <summary>
    /// Handles user updates.
    /// </summary>
    private static async Task<IResult> UpdateUserAsync(
        int id,
        UpdateUserRequest request,
        IUserService userService,
        IValidator<UpdateUserRequest> validator,
        CancellationToken cancellationToken)
    {
        var errors = await validator.ValidateToDictionaryAsync(request, cancellationToken);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        try
        {
            var result = await userService.UpdateAsync(id, request, cancellationToken);
            return result is null ? Results.NotFound() : Results.Ok(result);
        }
        catch (InvalidOperationException exception)
        {
            return Results.BadRequest(new { error = exception.Message });
        }
    }

    /// <summary>
    /// Handles user deletion.
    /// </summary>
    private static async Task<IResult> DeleteUserAsync(
        int id,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var deleted = await userService.DeleteAsync(id, cancellationToken);
        return deleted ? Results.NoContent() : Results.NotFound();
    }
}
