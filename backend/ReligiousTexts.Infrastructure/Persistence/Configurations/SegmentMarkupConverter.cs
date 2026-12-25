using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations;

/// <summary>
/// Stores <see cref="SegmentMarkup"/> as a <c>jsonb</c> object (TEXT_STORAGE_STRATEGY §3.2):
/// <c>{"schema":1,"nodes":[{"t":"text","v":"…"},{"t":"milestone","kind":"paragraph","style":"m"}]}</c>; schema 2 adds
/// <c>{"t":"span","style":"w","attrs":{"s":"G1722"},"nodes":[…]}</c> and
/// <c>{"t":"note","kind":"footnote","caller":"+","nodes":[…]}</c>. Schema 3 (witness transcriptions) has text and
/// <c>{"t":"break","kind":"line","skip":null}</c>, <c>{"t":"gap","kind":"line-remnant"}</c>,
/// <c>{"t":"unclear","nodes":[…]}</c>, <c>{"t":"supplied","code":"^","attr":null,"nodes":[…]}</c>,
/// <c>{"t":"abbr","code":"=","nodes":[…]}</c>, <c>{"t":"app","readings":[{"hand":"x","nodes":[…]},…]}</c>,
/// <c>{"t":"altverse","n":"12"}</c> and <c>{"t":"verse","code":"-"}</c>.
/// Reading is strict: an unknown property, node type or schema version is an error, never skipped. PostgreSQL's
/// <c>jsonb</c> does not keep the order of an object's keys (it stores shorter keys first), so a span's attributes are put
/// back into ordinal name order when read; a repeated name is still refused by the markup's invariants.
/// </summary>
internal sealed class SegmentMarkupConverter() : ValueConverter<SegmentMarkup?, string?>(
    markup => markup == null ? null : Serialize(markup), json => json == null ? null : Deserialize(json))
{
    // Markup is immutable and never changed in place; reference comparison is enough.
    public static readonly ValueComparer<SegmentMarkup?> Comparer = new(
        (a, b) => ReferenceEquals(a, b), m => m == null ? 0 : m.GetHashCode(), m => m);

    private static readonly JsonWriterOptions WriterOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static string Serialize(SegmentMarkup markup)
    {
        using var buffer = new MemoryStream();
        using (var writer = new Utf8JsonWriter(buffer, WriterOptions))
        {
            writer.WriteStartObject();
            writer.WriteNumber("schema", markup.SchemaVersion);
            WriteNodes(writer, markup.Nodes);
            writer.WriteEndObject();
        }

        return Encoding.UTF8.GetString(buffer.ToArray());
    }

    private static void WriteNodes(Utf8JsonWriter writer, IReadOnlyList<MarkupNode> nodes)
    {
        writer.WriteStartArray("nodes");
        foreach (var node in nodes)
        {
            writer.WriteStartObject();
            switch (node)
            {
                case MarkupText text:
                    writer.WriteString("t", "text");
                    writer.WriteString("v", text.Value);
                    break;
                case MarkupMilestone milestone:
                    writer.WriteString("t", "milestone");
                    writer.WriteString("kind", milestone.Kind);
                    writer.WriteString("style", milestone.Style);
                    break;
                case MarkupSpan span:
                    writer.WriteString("t", "span");
                    writer.WriteString("style", span.Style);
                    writer.WriteStartObject("attrs");
                    foreach (var attribute in span.Attributes)
                    {
                        writer.WriteString(attribute.Key, attribute.Value);
                    }

                    writer.WriteEndObject();
                    WriteNodes(writer, span.Nodes);
                    break;
                case MarkupNote note:
                    writer.WriteString("t", "note");
                    writer.WriteString("kind", note.Kind);
                    writer.WriteString("caller", note.Caller);
                    WriteNodes(writer, note.Nodes);
                    break;
                case MarkupBreak breakNode:
                    writer.WriteString("t", "break");
                    writer.WriteString("kind", breakNode.Kind);
                    writer.WriteString("skip", breakNode.Skip);
                    break;
                case MarkupGap gap:
                    writer.WriteString("t", "gap");
                    writer.WriteString("kind", gap.Kind);
                    break;
                case MarkupUnclear unclear:
                    writer.WriteString("t", "unclear");
                    WriteNodes(writer, unclear.Nodes);
                    break;
                case MarkupSupplied supplied:
                    writer.WriteString("t", "supplied");
                    writer.WriteString("code", supplied.Code);
                    writer.WriteString("attr", supplied.WordAttribute);
                    WriteNodes(writer, supplied.Nodes);
                    break;
                case MarkupAbbreviation abbreviation:
                    writer.WriteString("t", "abbr");
                    writer.WriteString("code", abbreviation.Code);
                    WriteNodes(writer, abbreviation.Nodes);
                    break;
                case MarkupCorrection correction:
                    writer.WriteString("t", "app");
                    writer.WriteStartArray("readings");
                    foreach (var reading in correction.Readings)
                    {
                        writer.WriteStartObject();
                        writer.WriteString("hand", reading.Hand);
                        WriteNodes(writer, reading.Nodes);
                        writer.WriteEndObject();
                    }

                    writer.WriteEndArray();
                    break;
                case MarkupAltVerse altVerse:
                    writer.WriteString("t", "altverse");
                    writer.WriteString("n", altVerse.Number);
                    break;
                case MarkupVerseStatus status:
                    writer.WriteString("t", "verse");
                    writer.WriteString("code", status.Code);
                    break;
                default:
                    throw new InvalidOperationException($"Unsupported markup node {node.GetType().Name}.");
            }

            writer.WriteEndObject();
        }

        writer.WriteEndArray();
    }

    public static SegmentMarkup Deserialize(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        Expect(root, "schema", "nodes");
        return SegmentMarkup.Create(root.GetProperty("schema").GetInt32(), ReadNodes(root.GetProperty("nodes")));
    }

    private static List<MarkupNode> ReadNodes(JsonElement array)
    {
        var nodes = new List<MarkupNode>();
        foreach (var node in array.EnumerateArray())
        {
            switch (node.GetProperty("t").GetString())
            {
                case "text":
                    Expect(node, "t", "v");
                    nodes.Add(new MarkupText(node.GetProperty("v").GetString()!));
                    break;
                case "milestone":
                    Expect(node, "t", "kind", "style");
                    nodes.Add(new MarkupMilestone(node.GetProperty("kind").GetString()!, node.GetProperty("style").GetString()));
                    break;
                case "span":
                    Expect(node, "t", "style", "attrs", "nodes");
                    var attributes = node.GetProperty("attrs").EnumerateObject()
                        .Select(p => new KeyValuePair<string, string>(p.Name, p.Value.GetString()
                            ?? throw new InvalidDataException("Stored segment markup has a span attribute without a value.")))
                        .OrderBy(a => a.Key, StringComparer.Ordinal)
                        .ToList();
                    nodes.Add(new MarkupSpan(node.GetProperty("style").GetString()!, attributes, ReadNodes(node.GetProperty("nodes"))));
                    break;
                case "note":
                    Expect(node, "t", "kind", "caller", "nodes");
                    nodes.Add(new MarkupNote(node.GetProperty("kind").GetString()!, node.GetProperty("caller").GetString(),
                        ReadNodes(node.GetProperty("nodes"))));
                    break;
                case "break":
                    Expect(node, "t", "kind", "skip");
                    nodes.Add(new MarkupBreak(node.GetProperty("kind").GetString()!, node.GetProperty("skip").GetString()));
                    break;
                case "gap":
                    Expect(node, "t", "kind");
                    nodes.Add(new MarkupGap(node.GetProperty("kind").GetString()!));
                    break;
                case "unclear":
                    Expect(node, "t", "nodes");
                    nodes.Add(new MarkupUnclear(ReadNodes(node.GetProperty("nodes"))));
                    break;
                case "supplied":
                    Expect(node, "t", "code", "attr", "nodes");
                    nodes.Add(new MarkupSupplied(node.GetProperty("code").GetString()!, ReadNodes(node.GetProperty("nodes")),
                        node.GetProperty("attr").GetString()));
                    break;
                case "abbr":
                    Expect(node, "t", "code", "nodes");
                    nodes.Add(new MarkupAbbreviation(node.GetProperty("code").GetString()!, ReadNodes(node.GetProperty("nodes"))));
                    break;
                case "app":
                    Expect(node, "t", "readings");
                    nodes.Add(new MarkupCorrection(node.GetProperty("readings").EnumerateArray().Select(r =>
                    {
                        Expect(r, "hand", "nodes");
                        return new MarkupReading(r.GetProperty("hand").GetString()!, ReadNodes(r.GetProperty("nodes")));
                    }).ToList()));
                    break;
                case "altverse":
                    Expect(node, "t", "n");
                    nodes.Add(new MarkupAltVerse(node.GetProperty("n").GetString()!));
                    break;
                case "verse":
                    Expect(node, "t", "code");
                    nodes.Add(new MarkupVerseStatus(node.GetProperty("code").GetString()!));
                    break;
                case var other:
                    throw new InvalidDataException($"Stored segment markup has an unknown node type '{other}'.");
            }
        }

        return nodes;
    }

    private static void Expect(JsonElement element, params string[] names)
    {
        var actual = element.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal).ToList();
        if (!actual.SequenceEqual(names.Order(StringComparer.Ordinal), StringComparer.Ordinal))
        {
            throw new InvalidDataException($"Stored segment markup has the properties [{string.Join(", ", actual)}], not [{string.Join(", ", names)}].");
        }
    }
}
