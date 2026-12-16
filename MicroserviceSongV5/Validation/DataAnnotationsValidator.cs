using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MicroserviceSongV5.Validation;

/// <summary>
/// Validates request DTOs using DataAnnotations and converts the failures into
/// the dictionary format expected by <c>TypedResults.ValidationProblem</c>.
/// </summary>
public static class DataAnnotationsValidator
{
    /// <summary>
    /// Validates <paramref name="model"/> and returns a dictionary of
    /// camelCase property names to error messages. An empty dictionary means
    /// the model is valid.
    /// </summary>
    public static Dictionary<string, string[]> Validate<T>(T model) where T : class
    {
        ArgumentNullException.ThrowIfNull(model);

        var validationResults = new List<ValidationResult>();

        // validateAllProperties: true is required to evaluate attributes on
        // every property, not just the first failing one.
        Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            validationResults,
            validateAllProperties: true);

        return validationResults
            .SelectMany(result =>
                // Object-level validation errors have no member name.
                (result.MemberNames.Any() ? result.MemberNames : new[] { string.Empty })
                    .Select(member => new
                    {
                        // Match the camelCase JSON property names used by the API,
                        // e.g. "songName" instead of "SongName".
                        Member = JsonNamingPolicy.CamelCase.ConvertName(member),
                        Message = result.ErrorMessage ?? "The value is invalid."
                    }))
            .GroupBy(error => error.Member)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Message).Distinct().ToArray());
    }
}
