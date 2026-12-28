using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace OnlineShop.Infrastructure.Persistence.Outbox;

/// <summary>
/// 背景服務：定期讀取尚未處理的 OutboxMessage，還原成領域事件後透過 MediatR Publish，
/// 交給對應的 INotificationHandler 處理。完全不佔用 API 請求的資源。
/// </summary>
public sealed class OutboxProcessor : BackgroundService
{
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(2);
    private const int BatchSize = 20;
    public const int MaxAttempts = 5;

    private readonly IServiceScopeFactory scopeFactory;
    private readonly OutboxSignal signal;
    private readonly ILogger<OutboxProcessor> logger;

    public OutboxProcessor(IServiceScopeFactory scopeFactory, OutboxSignal signal, ILogger<OutboxProcessor> logger)
    {
        this.scopeFactory = scopeFactory;
        this.signal = signal;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            int count = 0;
            try
            {
                count = await ProcessBatchAsync(stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "處理 Outbox 時發生錯誤");
            }

            // 這一批滿了代表可能還有，馬上處理下一批；
            // 否則等到下一次輪詢，或被 OutboxWakeUpInterceptor（可選）在 Commit 後提早叫醒
            if (count < BatchSize)
            {
                try { await signal.WaitAsync(PollingInterval, stoppingToken); }
                catch (OperationCanceledException) { break; }
            }
        }
    }

    /// <summary>處理一批待發佈的事件，回傳這一批的筆數。</summary>
    public async Task<int> ProcessBatchAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DBContext>();
        var now = DateTime.UtcNow;

        var messages = await db.OutboxMessages
            .Where(m => m.ProcessedOn == null
                     && m.Attempts < MaxAttempts
                     && (m.NextAttemptOn == null || m.NextAttemptOn <= now))
            .OrderBy(m => m.OccurredOn)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                var type = Type.GetType(message.Type)
                    ?? throw new InvalidOperationException($"找不到事件型別 {message.Type}");
                var notification = JsonSerializer.Deserialize(message.Content, type) as INotification
                    ?? throw new InvalidOperationException($"無法還原事件 {message.Type}");

                // 每個事件用獨立的 Scope，就像一個獨立的請求；Handler 拿到的 DBContext 與這裡互不影響
                using var handlerScope = scopeFactory.CreateScope();
                await handlerScope.ServiceProvider.GetRequiredService<IPublisher>().Publish(notification, cancellationToken);

                message.MarkProcessed(DateTime.UtcNow);
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                // 30 秒、1 分、2 分、4 分後重試，第 5 次失敗後不再重試，留在資料表供人工檢查
                var retryAfter = TimeSpan.FromSeconds(30 * Math.Pow(2, message.Attempts));
                message.MarkFailed(ex.ToString(), DateTime.UtcNow, retryAfter);
                logger.LogError(ex, "Outbox 事件 {MessageId}（{Type}）處理失敗，第 {Attempts} 次", message.Id, message.Type, message.Attempts);
            }

            // 每筆處理完就存檔，避免後面失敗時前面已成功的又被重送
            await db.SaveChangesAsync(cancellationToken);
        }

        return messages.Count;
    }
}
