using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using OnlineShop.Domain.Common;

namespace OnlineShop.Infrastructure.Persistence.Outbox;

/// <summary>
/// 監聽 DBContext 的 SaveChanges：把被追蹤的 Entity 身上的領域事件轉成 OutboxMessage，
/// 跟業務資料在同一次 SaveChanges（同一個交易）寫入。交易 Rollback 時，事件也一起消失。
/// </summary>
public sealed class DomainEventsToOutboxInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is not null) AddOutboxMessages(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null) AddOutboxMessages(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void AddOutboxMessages(DbContext context)
    {
        var now = DateTime.UtcNow;
        var messages = context.ChangeTracker.Entries<Entity>()
            .SelectMany(entry => entry.Entity.DequeueDomainEvents())
            .Select(domainEvent =>
            {
                var type = domainEvent.GetType();
                return OutboxMessage.Create(
                    $"{type.FullName}, {type.Assembly.GetName().Name}",
                    JsonSerializer.Serialize(domainEvent, type),
                    now);
            })
            .ToList();

        if (messages.Count > 0) context.Set<OutboxMessage>().AddRange(messages);
    }
}
