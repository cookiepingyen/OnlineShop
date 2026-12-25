using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Contracts.Data;

namespace OnlineShop.Infrastructure.Persistence;

// 手寫的 partial class：DBContext.cs 由 EF Core Power Tools 產生，重新產生時會被覆蓋，
// 所以 IUnitOfWork 的實作放在這裡。
public partial class DBContext : IUnitOfWork
{
    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<Task<TResult>> operation,
        Func<TResult, bool> commitWhen,
        CancellationToken cancellationToken = default)
    {
        // 已經在交易中（例如 Handler 內又 Send 了另一個 Request）→ 加入外層交易，由外層決定 Commit
        if (Database.CurrentTransaction != null)
        {
            return await operation();
        }

        // 透過 ExecutionStrategy 執行，之後啟用 EnableRetryOnFailure 時不需要修改
        var strategy = Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            // 重試時清除上一次失敗留下的追蹤狀態
            ChangeTracker.Clear();

            // 未 Commit 就離開 using 範圍（例如拋出例外）時，EF Core 會自動 Rollback
            await using var transaction = await Database.BeginTransactionAsync(cancellationToken);
            TResult result = await operation();

            if (commitWhen(result))
            {
                await transaction.CommitAsync(cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(cancellationToken);
            }

            return result;
        });
    }
}
