using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations;

/// <summary>
/// Stores a <see cref="LanguageTag"/> as its text in the recommended case. Reading parses it again, so a malformed
/// value in the database fails loudly instead of being materialized.
/// </summary>
internal sealed class LanguageTagConverter() : ValueConverter<LanguageTag, string>(
    tag => tag.Value, value => LanguageTag.Parse(value));
