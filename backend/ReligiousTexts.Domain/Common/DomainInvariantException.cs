namespace ReligiousTexts.Domain.Common;

/// <summary>
/// Thrown when a value or a state change violates a domain rule, for example a blank key, a malformed language tag
/// or publishing a revision that has not been validated.
/// From step 5 the Api maps it explicitly to HTTP 422 Problem Details (M04 blueprint §7, §12.1).
/// A null argument is a programming error, not a rule violation: it throws <see cref="ArgumentNullException"/>.
/// </summary>
public sealed class DomainInvariantException(string message) : Exception(message);
