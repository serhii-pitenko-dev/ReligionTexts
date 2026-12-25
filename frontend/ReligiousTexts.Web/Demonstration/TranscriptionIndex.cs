namespace ReligiousTexts.Web.Demonstration;

/// <summary>A correction or a regularization of the transcription, numbered in reading order, with its line.</summary>
public sealed record TranscriptionNote(TranscriptionNode Node, int Number, string Line);

/// <summary>
/// What the notes and the legend of a parsed transcription need (RDR-24, UI_UX_GUIDELINES §12.9): the corrections and
/// regularizations numbered in reading order, and the first example of each kind of marking the record holds. The
/// fragmentary-transcription and Witnesses demonstrations share it, so both number and explain the markings alike.
/// </summary>
public sealed class TranscriptionIndex
{
    // The legend lists only the kinds this record holds, each with its first occurrence, in this order.
    private static readonly string[] LegendOrder =
        ["LostCharacters", "IllegibleCharacters", "LostLinesUnknown", "Supplied", "Unclear", "Correction", "AddedAbove", "Erased", "Regularization", "Continues", "LineNumbers"];

    private readonly Dictionary<TranscriptionNode, int> _noteNumbers = new(ReferenceEqualityComparer.Instance);
    private readonly List<TranscriptionNote> _notes = [];

    private TranscriptionIndex()
    {
    }

    /// <summary>The note number of each correction and regularization, by reference.</summary>
    public IReadOnlyDictionary<TranscriptionNode, int> NoteNumbers => _noteNumbers;

    public IReadOnlyList<TranscriptionNote> Notes => _notes;

    /// <summary>The kinds of marking in the record, each with its first example (none for the line-level kinds).</summary>
    public IReadOnlyList<(string Key, TranscriptionNode? Example)> Legend { get; private set; } = [];

    public static TranscriptionIndex Build(ParsedTranscription transcription)
    {
        var index = new TranscriptionIndex();
        var examples = new Dictionary<string, TranscriptionNode?>();
        foreach (var line in transcription.Lines)
        {
            if (line.ContinuesWord)
            {
                examples.TryAdd("Continues", null);
            }

            index.Walk(line.Content, line.Number, examples, numberNotes: true);
        }

        examples.TryAdd("LineNumbers", null);
        index.Legend = LegendOrder.Where(examples.ContainsKey).Select(k => (k, examples[k])).ToList();
        return index;
    }

    private void Walk(IReadOnlyList<TranscriptionNode> nodes, string line, Dictionary<string, TranscriptionNode?> examples, bool numberNotes)
    {
        foreach (var node in nodes)
        {
            var (key, children) = Kind(node);
            if (key is not null)
            {
                examples.TryAdd(key, node);
            }

            if (numberNotes && node is Correction or Regularization)
            {
                var number = _notes.Count + 1;
                _noteNumbers[node] = number;
                _notes.Add(new TranscriptionNote(node, number, line));
            }

            foreach (var child in children)
            {
                Walk(child, line, examples, numberNotes: false);
            }
        }
    }

    private static (string? Key, IReadOnlyList<IReadOnlyList<TranscriptionNode>> Children) Kind(TranscriptionNode node) => node switch
    {
        TranscriptionGap gap => (gap.Kind.ToString(), []),
        SuppliedText s => ("Supplied", [s.Content]),
        UnclearText u => ("Unclear", [u.Content]),
        AddedAboveLine a => ("AddedAbove", [a.Content]),
        ErasedText e => ("Erased", [e.Content]),
        Correction c => ("Correction", [c.Corrected, c.FirstWritten]),
        Regularization r => ("Regularization", [r.Written, r.Regularized]),
        _ => (null, []),
    };
}
