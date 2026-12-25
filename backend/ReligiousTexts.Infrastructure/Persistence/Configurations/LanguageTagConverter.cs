using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ReligionTexts.Domain.Common;

namespace ReligionTexts.Infrastructure.Persistence.Configurations;

/// <summary>
/// Stores a <see cref="LanguageTag"/> as its text in the recommended case. Reading parses it again, so a malformed
/// value in the database fails loudly instead of being materialized.
/// </summary>
internal sealed class LanguageTagConverter() : ValueConverter<LanguageTag, string>(
    tag => tag.Value, value => LanguageTag.Parse(value));
