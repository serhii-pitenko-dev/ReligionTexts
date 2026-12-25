using ReligiousTexts.Application.Contracts.Library;

namespace ReligiousTexts.Web.Services;

/// <summary>
/// The tradition list of the catalogue API (<c>GET /api/traditions</c>) in the UI language, requested once and shared by
/// the navigation and the home page. A changed UI language reloads the app, so one list per app load is enough. A failed
/// request is not kept: the next page that asks, or a retry, requests the list again. There is no fallback list.
/// </summary>
public sealed class TraditionDirectory(ReaderApi api)
{
    private Task<ApiResult<IReadOnlyList<TraditionSummaryDto>>>? _request;

    /// <summary>Raised when a request starts or ends, so every view of the list renders the same state.</summary>
    public event Action? Changed;

    /// <summary>The finished result, or null while the list has not been requested or is loading.</summary>
    public ApiResult<IReadOnlyList<TraditionSummaryDto>>? Current { get; private set; }

    public Task<ApiResult<IReadOnlyList<TraditionSummaryDto>>> GetAsync()
    {
        // A request in progress and a list that arrived are shared. Any other ended request is not reused: a failure
        // result, and also a request that threw, which would otherwise be returned again with Current still null.
        if (_request is null || (_request.IsCompleted && _request is not { IsCompletedSuccessfully: true, Result.Outcome: ApiOutcome.Ok }))
        {
            _request = LoadAsync();
        }

        return _request;
    }

    public Task<ApiResult<IReadOnlyList<TraditionSummaryDto>>> RetryAsync()
    {
        _request = null;
        return GetAsync();
    }

    private async Task<ApiResult<IReadOnlyList<TraditionSummaryDto>>> LoadAsync()
    {
        Current = null;
        Changed?.Invoke();
        var result = await api.GetTraditionsAsync(Preferences.CurrentCulture, CancellationToken.None);
        Current = result;
        Changed?.Invoke();
        return result;
    }
}
