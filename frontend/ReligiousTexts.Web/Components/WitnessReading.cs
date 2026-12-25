using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.Localization;
using ReligiousTexts.Application.Contracts.TextualHistory;
using ReligiousTexts.Web.Resources;

namespace ReligiousTexts.Web.Components;

/// <summary>
/// The reading of one witness at one locus, from the markup the witness passage API serves (schema 3, CNTR MES; ROADMAP M09
/// stage 4, RDR-24, UI_UX_GUIDELINES §12.9). The source's characters are plain text content. Each kind of marking has its
/// own visual treatment, explained by <see cref="WitnessLegend"/>, and a text alternative in the interface language for
/// screen readers; the signs this site adds (brackets, slashes, ∅) are hidden from them, so source text, added signs and
/// labels stay apart. Supplied letters and words are shown as supplied, never as the witness's text. A correction shows
/// every reading with its hand, in the source's order. Breaks are the manuscript's layout and are shown as signs only;
/// a break with a count of skipped units says so. Written as a render tree, so no template whitespace enters the text.
/// </summary>
public sealed class WitnessReading : ComponentBase
{
    [Inject] private IStringLocalizer<WitnessText> T { get; set; } = default!;

    /// <summary>The markup nodes; when null the stored <see cref="Text"/> is shown as it is.</summary>
    [Parameter] public IReadOnlyList<WitnessMarkupNodeDto>? Nodes { get; set; }

    /// <summary>The stored first-hand text, for a segment without markup.</summary>
    [Parameter] public string? Text { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        if (Nodes is { } nodes)
        {
            RenderNodes(builder, nodes);
        }
        else
        {
            builder.AddContent(0, Text);
        }
    }

    private void RenderNodes(RenderTreeBuilder builder, IReadOnlyList<WitnessMarkupNodeDto> nodes)
    {
        for (var i = 0; i < nodes.Count; i++)
        {
            builder.OpenRegion(i);
            RenderNode(builder, nodes[i]);
            builder.CloseRegion();
        }
    }

    private void RenderNode(RenderTreeBuilder builder, WitnessMarkupNodeDto node)
    {
        switch (node.Type)
        {
            case "text":
                builder.AddContent(0, node.Value);
                break;
            case "break":
                Open(builder, "rt-wx-break", $"break-{node.Kind}");
                Sign(builder, 10, node.Kind switch { "page" => "‖", "column" => "¦", _ => "/" } + (node.Skip is { } shown ? shown : ""));
                if (node.Skip is { } skip)
                {
                    Label(builder, 11, skip == "0" ? T[$"Mark.Break.{node.Kind}.SkipUnknown"] : T[$"Mark.Break.{node.Kind}.Skip", skip]);
                }

                builder.CloseElement();
                break;
            case "gap":
                Open(builder, "rt-wx-gap", $"gap-{node.Kind}");
                Sign(builder, 10, node.Kind == "verse-remnant" ? "[⋯]" : "[…]");
                Label(builder, 11, T[node.Kind == "verse-remnant" ? "Mark.Gap.Verse" : "Mark.Gap.Line"]);
                builder.CloseElement();
                break;
            case "damaged":
                Wrapped(builder, "rt-wx-damaged", "damaged", T["Mark.Damaged.Start"], T["Mark.Damaged.End"], null, null, node.Nodes);
                break;
            case "supplied":
                var kind = SuppliedKind(node);
                Wrapped(builder, "rt-wx-supplied", $"supplied-{kind}", T[$"Mark.Supplied.{kind}.Start"], T["Mark.Supplied.End"], "[", "]", node.Nodes);
                break;
            case "abbreviation":
                var abbreviation = node.Code == "$" ? "Numeral" : "NomenSacrum";
                Open(builder, $"rt-wx-abbr rt-wx-{abbreviation.ToLowerInvariant()}", abbreviation == "Numeral" ? "numeral" : "nomen-sacrum");
                builder.OpenElement(10, "span");
                builder.AddAttribute(11, "class", "rt-wx-abbr-text");
                RenderNodes(builder, node.Nodes ?? []);
                builder.CloseElement();
                Label(builder, 12, T[$"Mark.{abbreviation}"]);
                builder.CloseElement();
                break;
            case "correction":
                RenderCorrection(builder, node);
                break;
            case "verse-status":
                Open(builder, "rt-wx-verse-status", "verse-status");
                Sign(builder, 10, node.Code == "-" ? "–" : node.Code ?? "");
                Label(builder, 11, node.Code == "-" ? T["Mark.VerseAbsent"] : T["Mark.VerseStatus", node.Code ?? ""]);
                builder.CloseElement();
                break;
            case "alternate-verse":
                Open(builder, "rt-wx-alt-verse", "alternate-verse");
                Sign(builder, 10, $"⋄{node.Value}");
                Label(builder, 11, T["Mark.AlternateVerse", node.Value ?? ""]);
                builder.CloseElement();
                break;
            default:
                // A node type this page does not know is shown with its content and named, never dropped silently.
                Open(builder, "rt-wx-unknown", "unknown");
                Label(builder, 10, T["Mark.Unknown", node.Type]);
                RenderNodes(builder, node.Nodes ?? []);
                builder.CloseElement();
                break;
        }
    }

    // CNTR: ^ marks missing letters; on a word with ^ letters, + or ~ before the word passes on to those letters.
    private static string SuppliedKind(WitnessMarkupNodeDto node) => (node.Code, node.WordAttribute) switch
    {
        ("^", "+") => "LettersApparent",
        ("^", "~") => "LettersAmbiguous",
        ("^", _) => "Letters",
        ("~", _) => "Word",
        ("+", _) => "WordApparent",
        ("+~", _) => "WordApparentOrder",
        _ => "Other",
    };

    private void RenderCorrection(RenderTreeBuilder builder, WitnessMarkupNodeDto node)
    {
        Open(builder, "rt-wx-correction", "correction");
        Label(builder, 10, T["Mark.Correction.Start"]);
        Sign(builder, 11, "⸢");
        builder.OpenRegion(12);
        var readings = node.Readings ?? [];
        for (var i = 0; i < readings.Count; i++)
        {
            var reading = readings[i];
            builder.OpenRegion(i);
            if (i > 0)
            {
                Sign(builder, 0, " | ");
            }

            builder.OpenElement(1, "span");
            builder.AddAttribute(2, "class", "rt-wx-reading");
            builder.AddAttribute(3, "data-hand", reading.Hand);
            builder.OpenElement(4, "span");
            builder.AddAttribute(5, "class", "rt-wx-hand");
            builder.AddAttribute(6, "aria-hidden", "true");
            builder.AddAttribute(7, "lang", System.Globalization.CultureInfo.CurrentUICulture.Name);
            builder.AddContent(8, HandMark(reading.Hand));
            builder.CloseElement();
            Label(builder, 9, HandLabel(reading.Hand));
            if (reading.Nodes.Count == 0)
            {
                Sign(builder, 10, "∅");
                Label(builder, 11, T["Mark.Correction.Empty"]);
            }
            else
            {
                builder.OpenRegion(12);
                RenderNodes(builder, reading.Nodes);
                builder.CloseRegion();
            }

            builder.CloseElement();
            builder.CloseRegion();
        }

        builder.CloseRegion();
        Sign(builder, 13, "⸣");
        Label(builder, 14, T["Mark.Correction.End"]);
        builder.CloseElement();
    }

    // The source's hand codes (CNTR Technical Reference §1.2.1.7): x the original scribe's uncorrected reading, no code the
    // original scribe's corrected reading, a, b, … later scribes. The visible mark keeps the code; the reading without one
    // gets the "corr." marker.
    private string HandMark(string hand) => hand switch
    {
        "" => T["Hand.Corrected.Short"],
        _ => hand,
    };

    private string HandLabel(string hand) => hand switch
    {
        "x" => T["Hand.Uncorrected"],
        "" => T["Hand.Corrected"],
        "a" => T["Hand.Second"],
        "b" => T["Hand.Third"],
        _ => T["Hand.Other", hand],
    };

    private void Wrapped(RenderTreeBuilder builder, string css, string mark, string start, string end, string? before, string? after,
        IReadOnlyList<WitnessMarkupNodeDto>? content)
    {
        Open(builder, css, mark);
        Label(builder, 10, start);
        if (before is not null)
        {
            Sign(builder, 11, before);
        }

        builder.OpenElement(12, "span");
        builder.AddAttribute(13, "class", $"{css}-text");
        RenderNodes(builder, content ?? []);
        builder.CloseElement();
        if (after is not null)
        {
            Sign(builder, 14, after);
        }

        Label(builder, 15, end);
        builder.CloseElement();
    }

    private static void Open(RenderTreeBuilder builder, string css, string mark)
    {
        builder.OpenElement(1, "span");
        builder.AddAttribute(2, "class", css);
        builder.AddAttribute(3, "data-mark", mark);
    }

    // A sign this site adds: seen, not read aloud, and never part of the source text.
    private static void Sign(RenderTreeBuilder builder, int sequence, string sign)
    {
        builder.OpenRegion(sequence);
        builder.OpenElement(0, "span");
        builder.AddAttribute(1, "class", "rt-wx-sign");
        builder.AddAttribute(2, "aria-hidden", "true");
        builder.AddContent(3, sign);
        builder.CloseElement();
        builder.CloseRegion();
    }

    // A label for screen readers, in the interface language. The spaces keep it apart from the text around it.
    private static void Label(RenderTreeBuilder builder, int sequence, string text)
    {
        builder.OpenRegion(sequence);
        builder.OpenElement(0, "span");
        builder.AddAttribute(1, "class", "rt-visually-hidden");
        builder.AddAttribute(2, "lang", System.Globalization.CultureInfo.CurrentUICulture.Name);
        builder.AddContent(3, $" {text} ");
        builder.CloseElement();
        builder.CloseRegion();
    }
}
