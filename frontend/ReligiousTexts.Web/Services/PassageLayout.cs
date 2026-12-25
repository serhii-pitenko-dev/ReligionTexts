namespace ReligiousTexts.Web.Services;

/// <summary>
/// How a passage quoted on its own is laid out: the research panel's selected text (UI_UX_GUIDELINES §11, §12). That text
/// keeps its stored whitespace, so the line breaks of a verse text or of a source's poetry stay visible (the Pali and the
/// English Dhammapada, the World English Bible's John). A dataset listed here stores line breaks inside a verse that come
/// from the source file's layout, not from its sentences: its passages are shown as one paragraph that wraps at the
/// available width, as the reader's text shows every passage. The stored text is never changed; only each run of
/// whitespace is shown as one space.
/// </summary>
public static class PassageLayout
{
    // eBible.org russyn (USFX), the Synodal Gospels: in Matthew 920 of 1,071 verses hold a blank line, mostly mid-sentence
    // ("Вы - соль земли. Если же\n\nсоль потеряет силу,", Matt.5.13); Luke and John hold only a final line break (Bridge
    // run 20261208-001, task 002).
    private static readonly HashSet<string> ProseDatasets = new(StringComparer.Ordinal) { "ebible-russyn" };

    /// <summary>True when the passages of the dataset are shown as flowing prose; false keeps the stored line breaks.</summary>
    public static bool FlowsAsProse(string? datasetKey) => datasetKey is not null && ProseDatasets.Contains(datasetKey);
}
