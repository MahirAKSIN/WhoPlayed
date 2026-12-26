namespace WhoPlayed.Infrastructure.Transfermarkt;

internal sealed class TransfermarktRequestGate : IDisposable
{
    private readonly SemaphoreSlim _throttle = new(1, 1);
    private DateTimeOffset _nextAllowedRequest = DateTimeOffset.MinValue;

    public async Task WaitAsync(CancellationToken cancellationToken)
    {
        await _throttle.WaitAsync(cancellationToken);
        try
        {
            var now = DateTimeOffset.UtcNow;
            if (_nextAllowedRequest > now)
            {
                await Task.Delay(_nextAllowedRequest - now, cancellationToken);
            }

            _nextAllowedRequest = DateTimeOffset.UtcNow.AddMilliseconds(1600);
        }
        finally
        {
            _throttle.Release();
        }
    }

    public void Dispose() => _throttle.Dispose();
}
