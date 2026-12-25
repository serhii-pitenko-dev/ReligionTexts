namespace ReligiousTexts.Application.Common.Exceptions;

/// <summary>
/// Thrown by a handler when a requested resource does not exist.
/// The Api maps it to HTTP 404 Problem Details (M04 blueprint §7, from step 5).
/// </summary>
public sealed class NotFoundException(string message) : Exception(message);
