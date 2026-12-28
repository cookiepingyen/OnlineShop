namespace OnlineShop.Infrastructure.Persistence.Outbox;

/// <summary>
/// 用來叫醒 OutboxProcessor 的訊號。多次 Notify 只會累積成一次喚醒。
/// </summary>
public sealed class OutboxSignal
{
    private readonly SemaphoreSlim semaphore = new(0, 1);

    public void Notify()
    {
        if (semaphore.CurrentCount > 0) return;
        try { semaphore.Release(); }
        catch (SemaphoreFullException) { /* 同時有人先叫醒了，忽略 */ }
    }

    /// <summary>等到被叫醒或逾時，兩者都會返回。</summary>
    public Task WaitAsync(TimeSpan timeout, CancellationToken cancellationToken)
        => semaphore.WaitAsync(timeout, cancellationToken);
}
