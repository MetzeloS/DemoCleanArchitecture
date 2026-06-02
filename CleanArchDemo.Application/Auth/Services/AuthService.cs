using CleanArchDemo.Application.Auth.DTOs;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace CleanArchDemo.Application.Auth.Services;

/// <summary>
/// Implements authentication operations for demo purposes.
/// </summary>
public sealed class AuthService : IAuthService
{
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtOptions _jwtOptions;

    /// <summary>
    /// Initializes a new instance of the authentication service.
    /// </summary>
    public AuthService(
        IValidator<LoginRequest> loginValidator,
        IJwtTokenService jwtTokenService,
        IOptions<JwtOptions> jwtOptions)
    {
        _loginValidator = loginValidator;
        _jwtTokenService = jwtTokenService;
        _jwtOptions = jwtOptions.Value;
    }

    /// <inheritdoc />
    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        await _loginValidator.ValidateAndThrowAsync(request, cancellationToken);

        if (!string.Equals(request.UserName, _jwtOptions.DemoUserName, StringComparison.Ordinal)
            || !string.Equals(request.Password, _jwtOptions.DemoPassword, StringComparison.Ordinal))
        {
            return null;
        }

        var tokenResult = _jwtTokenService.CreateToken(request.UserName);

        return new LoginResponse
        {
            AccessToken = tokenResult.Token,
            ExpiresAtUtc = tokenResult.ExpiresAtUtc
        };
    }
}
