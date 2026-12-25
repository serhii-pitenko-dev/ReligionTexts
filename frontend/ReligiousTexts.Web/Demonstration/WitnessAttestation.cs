namespace ReligiousTexts.Web.Demonstration;

// The isolated Witnesses demonstration (INT-03, RDR-23, TXH-02, UI_UX_GUIDELINES §12.7): the papyrus of P.Cair. Zen. 3
// 59450 as the one witness of its own text, never of John or of any catalogue work, and with no claim about other copies
// (docs/demo-samples/witness-attestation/MANIFEST.md). Its transcription comes from FragmentaryDemoSampleProvider, so it
// is the same SHA-checked record; what a line attests is read from that record's markup here, not stored.

/// <summary>
/// What the HGV record 1089 says about the papyrus, quoted verbatim. The record is pinned at idp.data commit d9387868
/// (FragmentaryDemoSampleProvider.HgvRecordUrl) and kept byte-identical in docs/demo-samples/witness-attestation/source/.
/// It records no holding institution, inventory number, place, hand or siglum, so none is given here either.
/// </summary>
public static class HgvWitnessRecord
{
    /// <summary>HGV's dating (<c>origDate</c>), shown as HGV's, as text: its numeric bounds are not displayed.</summary>
    public const string Date = "Mitte III v.Chr.";

    /// <summary>HGV's stated basis for the date (its general commentary).</summary>
    public const string DateBasis = "Datierung nach dem Rahmen des Zenon - Archivs.";

    /// <summary>The project credited for the metadata (idp.data README: CC BY 3.0, "with copyright and attribution to the
    /// respective projects").</summary>
    public const string Name = "Heidelberger Gesamtverzeichnis der Griechischen Papyrusurkunden Ägyptens";
}

/// <summary>The attestation status a line has, when the transcription's markup gives exactly one (TXH-02).</summary>
public enum LineStatus
{
    /// <summary>Transcribed text, with nothing at the line marked as lost, illegible or supplied.</summary>
    PresentInSurvivingText,

    /// <summary>Only a loss marked as such at the line: no text, nothing illegible, nothing supplied.</summary>
    PhysicallyMissingOrDamaged,

    /// <summary>The line holds surviving text and also lost, illegible or supplied text, so no single status is given.</summary>
    Breakdown,
}

/// <summary>
/// What the transcription records at one edition line, read from its markup in the reading the line shows (the corrected
/// text of a correction, the spelling as written of a regularization). These are the source's statements, not an
/// examination of the papyrus. Illegible characters are counted apart from lost ones, because the source gives no cause.
/// </summary>
public sealed record LineEvidence(
    bool HasSurvivingText,
    IReadOnlyList<IReadOnlyList<TranscriptionNode>> Unclear,
    IReadOnlyList<IReadOnlyList<TranscriptionNode>> Supplied,
    int LostCharacters,
    int IllegibleCharacters,
    bool LostLinesBeginHere)
{
    public LineStatus Status =>
        HasSurvivingText && Supplied.Count == 0 && LostCharacters == 0 && IllegibleCharacters == 0 && !LostLinesBeginHere
            ? LineStatus.PresentInSurvivingText
            : !HasSurvivingText && Supplied.Count == 0 && IllegibleCharacters == 0 && (LostCharacters > 0 || LostLinesBeginHere)
                ? LineStatus.PhysicallyMissingOrDamaged
                : LineStatus.Breakdown;

    public static LineEvidence Read(TranscriptionLine line)
    {
        var unclear = new List<IReadOnlyList<TranscriptionNode>>();
        var supplied = new List<IReadOnlyList<TranscriptionNode>>();
        var surviving = false;
        var lost = 0;
        var illegible = 0;
        var lostLines = false;

        void Walk(IReadOnlyList<TranscriptionNode> nodes)
        {
            foreach (var node in nodes)
            {
                switch (node)
                {
                    case TranscriptionText text:
                        surviving |= !string.IsNullOrWhiteSpace(text.Text);
                        break;
                    case TranscriptionGap { Kind: GapKind.LostCharacters, Quantity: { } count }:
                        lost += count;
                        break;
                    case TranscriptionGap { Kind: GapKind.IllegibleCharacters, Quantity: { } count }:
                        illegible += count;
                        break;
                    case TranscriptionGap { Kind: GapKind.LostLinesUnknown }:
                        lostLines = true;
                        break;
                    // Supplied text is the editor's, not the papyrus's: it is listed, never counted as surviving.
                    case SuppliedText s:
                        supplied.Add(s.Content);
                        break;
                    case UnclearText u:
                        unclear.Add(u.Content);
                        Walk(u.Content);
                        break;
                    case AddedAboveLine a:
                        Walk(a.Content);
                        break;
                    case ErasedText e:
                        Walk(e.Content);
                        break;
                    case Correction c:
                        Walk(c.Corrected);
                        break;
                    case Regularization r:
                        Walk(r.Written);
                        break;
                    default:
                        // The parser produces no other node; a new kind must be read here before a status is given.
                        throw new NotSupportedException(node.GetType().Name);
                }
            }
        }

        Walk(line.Content);
        return new LineEvidence(surviving, unclear, supplied, lost, illegible, lostLines);
    }
}
