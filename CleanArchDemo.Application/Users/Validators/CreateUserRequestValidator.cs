using FluentValidation;

namespace CleanArchDemo.Application.Users.DTOs;

/// <summary>
/// Validates user creation requests.
/// </summary>
public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    /// <summary>
    /// Initializes validation rules for creating a user.
    /// </summary>
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.BuildingId).GreaterThan(0);
    }
}
