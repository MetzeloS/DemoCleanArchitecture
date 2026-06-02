using FluentValidation;

namespace CleanArchDemo.Application.Buildings.DTOs;

/// <summary>
/// Validates building update requests.
/// </summary>
public sealed class UpdateBuildingRequestValidator : AbstractValidator<UpdateBuildingRequest>
{
    /// <summary>
    /// Initializes validation rules for updating a building.
    /// </summary>
    public UpdateBuildingRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(250);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
    }
}
