namespace ReligiousTexts.Domain.Sources;

/// <summary>
/// The nine separately decided uses of a dataset (D-084, D-094; PROVENANCE_AND_RIGHTS §4.2).
/// Every use needs its own evaluated assessment and its own owner authorization; one never implies another.
/// </summary>
public enum UsageType
{
    /// <summary>Storing the acquired files and their content locally.</summary>
    LocalStorage = 1,

    /// <summary>Display to the local operator only (D-094, R-39). Requires <see cref="LocalStorage"/>.</summary>
    PrivateReading = 2,

    /// <summary>Display to anyone else, including a small invited group (R-39).</summary>
    PublicDisplay = 3,

    Redistribution = 4,

    LexicalIndexing = 5,

    Embeddings = 6,

    /// <summary>RAG and non-training LLM analysis.</summary>
    LlmInference = 7,

    ModelTraining = 8,

    CommercialUse = 9,
}
