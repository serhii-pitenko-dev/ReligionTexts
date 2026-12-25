namespace ReligiousTexts.Application.Sources.Curation;

/// <summary>
/// The curated source records cannot be used: their folder is missing or unreadable, a file cannot be read or parsed,
/// or the records break a catalogue rule. The message is controlled: it names the folder, or the record by its number
/// in file-name order, the category of the failure and, for JSON, the line and byte position. It never quotes file
/// names, keys, JSON property names or paths, or parser messages. The original exception, if any, is the inner
/// exception and is not meant to be shown.
/// </summary>
public sealed class CuratedSourceRecordsException(string message, Exception? innerException = null)
    : Exception(message, innerException);
