using CleanArchDemo.Application.Buildings.DTOs;
using CleanArchDemo.Application.Buildings.Services;
using CleanArchDemo.Application.Common.Validation;
using FluentValidation;

namespace CleanArchDemo.Api.Endpoints;

/// <summary>
/// Defines building endpoint mappings.
/// </summary>
public static class BuildingEndpoints
{
    /// <summary>
    /// Maps building CRUD endpoints.
    /// </summary>
    public static IEndpointRouteBuilder MapBuildingEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/api/buildings")
            .WithTags("Buildings")
            .RequireAuthorization();

        group.MapGet(string.Empty, GetBuildingsAsync)
            .WithName("GetBuildings")
            .WithSummary("Gets paged buildings with optional filters.");

        group.MapGet("/{id:int}", GetBuildingByIdAsync)
            .WithName("GetBuildingById")
            .WithSummary("Gets a building by identifier.");

        group.MapPost(string.Empty, CreateBuildingAsync)
            .WithName("CreateBuilding")
            .WithSummary("Creates a building.");

        group.MapPut("/{id:int}", UpdateBuildingAsync)
            .WithName("UpdateBuilding")
            .WithSummary("Updates a building.");

        group.MapDelete("/{id:int}", DeleteBuildingAsync)
            .WithName("DeleteBuilding")
            .WithSummary("Deletes a building.");

        return endpoints;
    }

    /// <summary>
    /// Handles building list requests.
    /// </summary>
    private static async Task<IResult> GetBuildingsAsync(
        [AsParameters] GetBuildingsRequest request,
        IBuildingService buildingService,
        CancellationToken cancellationToken)
    {
        var result = await buildingService.GetPagedAsync(request, cancellationToken);
        return Results.Ok(result);
    }

    /// <summary>
    /// Handles building retrieval by identifier.
    /// </summary>
    private static async Task<IResult> GetBuildingByIdAsync(
        int id,
        IBuildingService buildingService,
        CancellationToken cancellationToken)
    {
        var result = await buildingService.GetByIdAsync(id, cancellationToken);
        return result is null ? Results.NotFound() : Results.Ok(result);
    }

    /// <summary>
    /// Handles building creation.
    /// </summary>
    private static async Task<IResult> CreateBuildingAsync(
        CreateBuildingRequest request,
        IBuildingService buildingService,
        IValidator<CreateBuildingRequest> validator,
        CancellationToken cancellationToken)
    {
        var errors = await validator.ValidateToDictionaryAsync(request, cancellationToken);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var result = await buildingService.CreateAsync(request, cancellationToken);
        return Results.Created($"/api/buildings/{result.Id}", result);
    }

    /// <summary>
    /// Handles building updates.
    /// </summary>
    private static async Task<IResult> UpdateBuildingAsync(
        int id,
        UpdateBuildingRequest request,
        IBuildingService buildingService,
        IValidator<UpdateBuildingRequest> validator,
        CancellationToken cancellationToken)
    {
        var errors = await validator.ValidateToDictionaryAsync(request, cancellationToken);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var result = await buildingService.UpdateAsync(id, request, cancellationToken);
        return result is null ? Results.NotFound() : Results.Ok(result);
    }

    /// <summary>
    /// Handles building deletion.
    /// </summary>
    private static async Task<IResult> DeleteBuildingAsync(
        int id,
        IBuildingService buildingService,
        CancellationToken cancellationToken)
    {
        var result = await buildingService.DeleteAsync(id, cancellationToken);

        if (!result.Found)
        {
            return Results.NotFound();
        }

        if (result.HasRelatedUsers)
        {
            return Results.BadRequest(new { error = "Building has related users and cannot be deleted." });
        }

        return Results.NoContent();
    }
}
