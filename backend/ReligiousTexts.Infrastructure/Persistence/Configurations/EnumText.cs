using System.Collections.Frozen;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations;

/// <summary>
/// Enums are stored as snake_case text with a check constraint (PERSISTENCE_DESIGN §2), for example
/// <c>TranslationEdition</c> as <c>translation_edition</c>. Reading an unknown value fails instead of guessing.
/// </summary>
internal static class EnumText
{
    public static PropertyBuilder<TEnum> HasEnumText<TEnum>(this PropertyBuilder<TEnum> property)
        where TEnum : struct, Enum =>
        property.HasConversion(new EnumTextConverter<TEnum>()).HasColumnType("text");

    public static PropertyBuilder<TEnum?> HasEnumText<TEnum>(this PropertyBuilder<TEnum?> property)
        where TEnum : struct, Enum =>
        property.HasConversion(new EnumTextConverter<TEnum>()).HasColumnType("text");

    /// <summary>The SQL of a check constraint that admits exactly the enum's stored values.</summary>
    public static string Check<TEnum>(string column) where TEnum : struct, Enum =>
        $"{column} IN ({string.Join(", ", Values<TEnum>.ToText.Values.Select(v => $"'{v}'"))})";

    public static string ToText<TEnum>(TEnum value) where TEnum : struct, Enum =>
        Values<TEnum>.ToText.TryGetValue(value, out var text)
            ? text
            : throw new InvalidOperationException($"{value} is not a defined {typeof(TEnum).Name} value and cannot be stored.");

    public static TEnum FromText<TEnum>(string text) where TEnum : struct, Enum =>
        Values<TEnum>.FromText.TryGetValue(text, out var value)
            ? value
            : throw new InvalidOperationException($"'{text}' is not a stored {typeof(TEnum).Name} value.");

    private static string SnakeCase(string name)
    {
        var builder = new StringBuilder(name.Length + 4);
        for (var i = 0; i < name.Length; i++)
        {
            if (char.IsUpper(name[i]) && i > 0)
            {
                builder.Append('_');
            }

            builder.Append(char.ToLowerInvariant(name[i]));
        }

        return builder.ToString();
    }

    private static class Values<TEnum> where TEnum : struct, Enum
    {
        public static readonly FrozenDictionary<TEnum, string> ToText =
            Enum.GetValues<TEnum>().ToFrozenDictionary(v => v, v => SnakeCase(v.ToString()));

        public static readonly FrozenDictionary<string, TEnum> FromText =
            ToText.ToFrozenDictionary(p => p.Value, p => p.Key, StringComparer.Ordinal);
    }

    private sealed class EnumTextConverter<TEnum>() : ValueConverter<TEnum, string>(
        value => ToText(value), text => FromText<TEnum>(text)) where TEnum : struct, Enum;
}
