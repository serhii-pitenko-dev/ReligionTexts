namespace ReligiousTexts.Application.Common.Locking;

/// <summary>
/// A named lock held across processes for the duration of an acquisition or import, so that two runs of the same
/// work never interleave. The implementation uses PostgreSQL session advisory locks; the database constraints remain
/// the final guarantee.
/// </summary>
public interface IExclusiveLock
{
    /// <summary>Takes the lock without waiting, or returns null when another process holds it.</summary>
    Task<IAsyncDisposable?> TryAcquireAsync(string name, CancellationToken cancellationToken);
}
