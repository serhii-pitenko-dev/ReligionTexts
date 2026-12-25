namespace ReligiousTexts.Application.Common.Exceptions;

/// <summary>
/// Thrown by a handler when request parameters are malformed or out of range, for example a page size above the limit
/// or an unsupported language. The Api maps it to HTTP 400 Problem Details with the field errors.
/// </summary>
public sealed class RequestValidationException(IReadOnlyDictionary<string, string[]> errors)
    : Exception("One or more request parameters are invalid.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;

    public static RequestValidationException For(string field, string error) => new(
        new Dictionary<string, string[]> { [field] = [error] });
}
