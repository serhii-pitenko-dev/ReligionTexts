using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.Localization;
using ReligiousTexts.Web.Localization;
using ReligiousTexts.Web.Resources;

namespace ReligiousTexts.Web.Demonstration;

/// <summary>
/// Renders transcription nodes for the fragmentary-transcription demonstration (RDR-24, UI_UX_GUIDELINES §12.9). The
/// source's characters are plain text content. The signs this site adds (brackets, dots, boxes, slashes, ⟦ ⟧) are
/// hidden from screen readers, which hear a label in the interface language instead, so the source text, the added
/// signs and the labels stay apart. Of a correction or a regularization only one reading is shown here, the corrected
/// text or the spelling as written, with a marker for the note that gives the other: two alternative readings are never
/// run together. Written as a render tree, so no template whitespace can enter the text.
/// </summary>
public sealed class TranscriptionView : ComponentBase
{
    [Inject] private IStringLocalizer<DemoText> T { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<TranscriptionNode> Nodes { get; set; } = [];

    /// <summary>The note numbers of corrections and regularizations, by reference; without one, no marker is shown.</summary>
    [Parameter] public IReadOnlyDictionary<TranscriptionNode, int>? NoteNumbers { get; set; }

    /// <summary>With a handler, a marker is a button that goes to its note; without one (the legend), only a sign.</summary>
    [Parameter] public EventCallback<int> OnNoteSelected { get; set; }

    /// <summary>Receives each marker button, so that a note can send focus back to it.</summary>
    [Parameter] public Action<int, ElementReference>? CaptureMarker { get; set; }

    private static string Ui => System.Globalization.CultureInfo.CurrentUICulture.Name;

    protected override void BuildRenderTree(RenderTreeBuilder builder) => RenderNodes(builder, Nodes);

    private void RenderNodes(RenderTreeBuilder builder, IReadOnlyList<TranscriptionNode> nodes)
    {
        for (var i = 0; i < nodes.Count; i++)
        {
            builder.OpenRegion(i);
            RenderNode(builder, nodes[i]);
            builder.CloseRegion();
        }
    }

    private void RenderNode(RenderTreeBuilder builder, TranscriptionNode node)
    {
        switch (node)
        {
            case TranscriptionText text:
                builder.AddContent(0, text.Text);
                break;
            case TranscriptionGap { Kind: GapKind.LostCharacters, Quantity: { } count }:
                Open(builder, "rt-tx-gap", "lost-characters");
                Sign(builder, 10, $"[{new string('.', count)}]");
                Label(builder, 11, T.Plural("Demo.Mark.LostCharacters", count));
                builder.CloseElement();
                break;
            case TranscriptionGap { Kind: GapKind.IllegibleCharacters, Quantity: { } count }:
                Open(builder, "rt-tx-illegible", "illegible");
                builder.OpenRegion(10);
                for (var i = 0; i < count; i++)
                {
                    builder.OpenRegion(i);
                    builder.OpenElement(0, "span");
                    builder.AddAttribute(1, "class", "rt-tx-illegible-box");
                    builder.AddAttribute(2, "aria-hidden", "true");
                    builder.CloseElement();
                    builder.CloseRegion();
                }

                builder.CloseRegion();
                Label(builder, 11, T.Plural("Demo.Mark.Illegible", count));
                builder.CloseElement();
                break;
            case TranscriptionGap { Kind: GapKind.LostLinesUnknown }:
                Open(builder, "rt-tx-lost-lines", "lost-lines");
                Sign(builder, 10, "– – – – – –");
                Label(builder, 11, T["Demo.Mark.LostLines"]);
                builder.CloseElement();
                break;
            case SuppliedText supplied:
                Wrapped(builder, "rt-tx-supplied", "supplied", "Demo.Mark.Supplied", "[", "]", supplied.Content);
                break;
            case UnclearText unclear:
                Wrapped(builder, "rt-tx-unclear", "unclear", "Demo.Mark.Unclear", null, null, unclear.Content);
                break;
            case AddedAboveLine added:
                Wrapped(builder, "rt-tx-above", "added-above", "Demo.Mark.Above", "\\", "/", added.Content);
                break;
            case ErasedText erased:
                Wrapped(builder, "rt-tx-erased", "erased", "Demo.Mark.Erased", "⟦", "⟧", erased.Content);
                break;
            case Correction correction:
                Alternative(builder, node, "rt-tx-corrected", "correction", "Demo.Mark.Corrected", "Demo.Mark.CorrectionRef", correction.Corrected);
                break;
            case Regularization regularization:
                Alternative(builder, node, "rt-tx-written", "regularization", "Demo.Mark.Written", "Demo.Mark.RegularizationRef", regularization.Written);
                break;
            default:
                // The parser produces no other node; a new kind must get its own treatment before it can be shown.
                throw new NotSupportedException(node.GetType().Name);
        }
    }

    private void Wrapped(RenderTreeBuilder builder, string css, string mark, string label, string? before, string? after, IReadOnlyList<TranscriptionNode> content)
    {
        Open(builder, css, mark);
        Label(builder, 10, T[$"{label}.Start"]);
        if (before is not null)
        {
            Sign(builder, 11, before);
        }

        builder.OpenElement(12, "span");
        builder.AddAttribute(13, "class", $"{css}-text");
        RenderNodes(builder, content);
        builder.CloseElement();
        if (after is not null)
        {
            Sign(builder, 14, after);
        }

        Label(builder, 15, T[$"{label}.End"]);
        builder.CloseElement();
    }

    private void Alternative(RenderTreeBuilder builder, TranscriptionNode node, string css, string mark, string label, string reference, IReadOnlyList<TranscriptionNode> shown)
    {
        var number = NoteNumbers is not null && NoteNumbers.TryGetValue(node, out var n) ? n : (int?)null;
        Open(builder, css, mark);
        if (number is not null)
        {
            builder.AddAttribute(4, "data-note", number.Value);
        }

        Label(builder, 10, T[$"{label}.Start"]);
        builder.OpenElement(12, "span");
        builder.AddAttribute(13, "class", $"{css}-text");
        RenderNodes(builder, shown);
        builder.CloseElement();
        Label(builder, 15, T[$"{label}.End"]);
        if (number is { } note)
        {
            builder.OpenRegion(16);
            if (OnNoteSelected.HasDelegate)
            {
                // A button, not a link: it moves focus to the note and changes no address (UI_UX_GUIDELINES §15).
                builder.OpenElement(0, "button");
                builder.AddAttribute(1, "type", "button");
                builder.AddAttribute(2, "class", "rt-tx-noteref");
                builder.AddAttribute(3, "lang", Ui);
                builder.AddAttribute(4, "data-note-ref", note);
                builder.AddAttribute(5, "onclick", EventCallback.Factory.Create(this, () => OnNoteSelected.InvokeAsync(note)));
                builder.AddElementReferenceCapture(6, element => CaptureMarker?.Invoke(note, element));
                builder.AddContent(7, T[reference, note]);
                builder.OpenElement(8, "span");
                builder.AddAttribute(9, "class", "rt-visually-hidden");
                builder.AddContent(10, $" {T[$"{reference}.Action", note]}");
                builder.CloseElement();
                builder.CloseElement();
            }
            else
            {
                builder.OpenElement(11, "span");
                builder.AddAttribute(12, "class", "rt-tx-noteref");
                builder.AddAttribute(13, "aria-hidden", "true");
                builder.AddAttribute(14, "lang", Ui);
                builder.AddContent(15, T[reference, note]);
                builder.CloseElement();
            }

            builder.CloseRegion();
        }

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
        builder.AddAttribute(1, "class", "rt-tx-sign");
        builder.AddAttribute(2, "aria-hidden", "true");
        builder.AddContent(3, sign);
        builder.CloseElement();
        builder.CloseRegion();
    }

    // A label for screen readers, in the interface language. The spaces keep it apart from the Greek around it.
    private static void Label(RenderTreeBuilder builder, int sequence, string text)
    {
        builder.OpenRegion(sequence);
        builder.OpenElement(0, "span");
        builder.AddAttribute(1, "class", "rt-visually-hidden");
        builder.AddAttribute(2, "lang", Ui);
        builder.AddContent(3, $" {text} ");
        builder.CloseElement();
        builder.CloseRegion();
    }
}
