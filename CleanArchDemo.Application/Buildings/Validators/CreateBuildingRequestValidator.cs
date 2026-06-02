using FluentValidation;

namespace CleanArchDemo.Application.Buildings.DTOs;

/// <summary>
/// Validates building creation requests.
/// </summary>
public sealed class CreateBuildingRequestValidator : AbstractValidator<CreateBuildingRequest>
{
    /// <summary>
    /// Initializes validation rules for creating a building.
    /// </summary>
    public CreateBuildingRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(250);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
    }
}
