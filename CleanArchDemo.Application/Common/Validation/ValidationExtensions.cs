using FluentValidation;

namespace CleanArchDemo.Application.Common.Validation;

/// <summary>
/// Provides shared validation helper methods.
/// </summary>
public static class ValidationExtensions
{
    /// <summary>
    /// Validates an object and returns a dictionary of validation errors.
    /// </summary>
    public static async Task<Dictionary<string, string[]>> ValidateToDictionaryAsync<T>(
        this IValidator<T> validator,
        T instance,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(instance, cancellationToken);

        return validationResult.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(
                x => x.Key,
                x => x.Select(error => error.ErrorMessage).Distinct().ToArray());
    }
}
