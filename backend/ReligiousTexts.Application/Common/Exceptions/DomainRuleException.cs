namespace ReligiousTexts.Application.Common.Exceptions;

/// <summary>
/// Thrown by a handler when a request violates a business rule, for example a duplicate key.
/// The Api maps it to HTTP 422 Problem Details (M04 blueprint §7, from step 5).
/// </summary>
public sealed class DomainRuleException(string message) : Exception(message);
