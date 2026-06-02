using CleanArchDemo.Application.Auth.DTOs;
using FluentValidation;

namespace CleanArchDemo.Application.Auth.Validators;

/// <summary>
/// Validates login requests.
/// </summary>
public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    /// <summary>
    /// Initializes validation rules for login.
    /// </summary>
    public LoginRequestValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(100);
    }
}
