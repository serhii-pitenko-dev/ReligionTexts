namespace ReligiousTexts.Web.Collections;

/// <summary>Links and values shared by the collection pages (M07-B).</summary>
public static class CollectionPresentation
{
    /// <summary>The API's contents value of a collection that lists only the works available in this library.</summary>
    public const string PartialSelection = "PartialSelection";

    public static string Href(string collectionKey) => $"collections/{Uri.EscapeDataString(collectionKey)}";
}
