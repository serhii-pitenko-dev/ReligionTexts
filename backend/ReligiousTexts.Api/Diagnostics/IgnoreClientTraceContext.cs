using System.Diagnostics;

namespace ReligiousTexts.Api.Diagnostics;

/// <summary>
/// The propagator ASP.NET Core uses for incoming requests (INF-11). It ignores the trace context and baggage a client
/// sends (<c>traceparent</c>, <c>tracestate</c>, <c>baggage</c>, <c>Request-Id</c>, <c>Correlation-Context</c>).
/// </summary>
/// <remarks>
/// ASP.NET Core starts an Activity per request only when something listens, such as a tracing agent. That Activity then
/// starts a new trace instead of continuing the client's, so the <c>TraceId</c> and <c>ParentId</c> scopes that the
/// logger adds hold no client values. Outgoing requests are not affected: HttpClient uses
/// <see cref="DistributedContextPropagator.Current"/>, not this service.
/// </remarks>
internal sealed class IgnoreClientTraceContext : DistributedContextPropagator
{
    private static readonly DistributedContextPropagator Default = CreateDefaultPropagator();

    public override IReadOnlyCollection<string> Fields => Default.Fields;

    public override void Inject(Activity? activity, object? carrier, PropagatorSetterCallback? setter) =>
        Default.Inject(activity, carrier, setter);

    public override void ExtractTraceIdAndState(object? carrier, PropagatorGetterCallback? getter, out string? traceId,
        out string? traceState)
    {
        traceId = null;
        traceState = null;
    }

    public override IEnumerable<KeyValuePair<string, string?>>? ExtractBaggage(object? carrier, PropagatorGetterCallback? getter) =>
        null;
}
