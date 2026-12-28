using System.Data.Common;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace OnlineShop.Infrastructure.Persistence.Outbox;

/// <summary>
/// 【可選】寫入的 OutboxMessage 一 Commit 就叫醒 OutboxProcessor，不用等下一次輪詢（預設 2 秒）。
/// 不需要的話，把 OnlineShopDBRegistration 裡註冊這個 Interceptor 的地方拿掉即可，
/// OutboxProcessor 會自動退回純輪詢，功能不受影響。
///
/// 判斷「什麼時候算 Commit」：
/// - 在交易中（例如 TransactionBehavior）：等交易 Commit 才叫醒；Rollback 就不叫醒。
/// - 沒有交易：SaveChanges 本身就是一個交易，存檔成功就叫醒。
/// </summary>
public sealed class OutboxWakeUpInterceptor : DbTransactionInterceptor, ISaveChangesInterceptor
{
    private sealed class Pending { }

    // 記錄哪些 DBContext 已寫入 Outbox 但還沒 Commit；DBContext 被回收時自動移除
    private readonly ConditionalWeakTable<DbContext, Pending> pending = new();
    private readonly OutboxSignal signal;

    public OutboxWakeUpInterceptor(OutboxSignal signal)
    {
        this.signal = signal;
    }

    // ---- SaveChanges ----

    // 必須註冊在 DomainEventsToOutboxInterceptor 之後，才看得到它剛加入的 OutboxMessage
    public InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        MarkIfOutboxAdded(eventData.Context);
        return result;
    }

    public ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        MarkIfOutboxAdded(eventData.Context);
        return ValueTask.FromResult(result);
    }

    public int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        NotifyIfCommittedWithoutTransaction(eventData.Context);
        return result;
    }

    public ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        NotifyIfCommittedWithoutTransaction(eventData.Context);
        return ValueTask.FromResult(result);
    }

    public void SaveChangesFailed(DbContextErrorEventData eventData) => ClearIfNoTransaction(eventData.Context);

    public Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        ClearIfNoTransaction(eventData.Context);
        return Task.CompletedTask;
    }

    // ---- Transaction ----

    public override void TransactionCommitted(DbTransaction transaction, TransactionEndEventData eventData)
        => NotifyIfPending(eventData.Context);

    public override Task TransactionCommittedAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        NotifyIfPending(eventData.Context);
        return Task.CompletedTask;
    }

    public override void TransactionRolledBack(DbTransaction transaction, TransactionEndEventData eventData)
        => Clear(eventData.Context);

    public override Task TransactionRolledBackAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        Clear(eventData.Context);
        return Task.CompletedTask;
    }

    // 交易沒有 Commit 就被 Dispose（例如拋出例外）時，EF 不一定會觸發 RolledBack，這裡一併清掉
    public override void TransactionFailed(DbTransaction transaction, TransactionErrorEventData eventData)
        => Clear(eventData.Context);

    public override Task TransactionFailedAsync(DbTransaction transaction, TransactionErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        Clear(eventData.Context);
        return Task.CompletedTask;
    }

    // ---- helpers ----

    private void MarkIfOutboxAdded(DbContext? context)
    {
        if (context is null) return;
        if (context.ChangeTracker.Entries<OutboxMessage>().Any(e => e.State == EntityState.Added))
            pending.AddOrUpdate(context, new Pending());
    }

    private void NotifyIfCommittedWithoutTransaction(DbContext? context)
    {
        if (context?.Database.CurrentTransaction is null) NotifyIfPending(context);
    }

    private void ClearIfNoTransaction(DbContext? context)
    {
        if (context?.Database.CurrentTransaction is null) Clear(context);
    }

    private void NotifyIfPending(DbContext? context)
    {
        if (context is not null && pending.Remove(context)) signal.Notify();
    }

    private void Clear(DbContext? context)
    {
        if (context is not null) pending.Remove(context);
    }
}
