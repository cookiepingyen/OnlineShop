namespace OnlineShop.Infrastructure.Persistence.Outbox;

/// <summary>
/// 待發佈的領域事件。與業務資料在同一個交易內寫入，所以「資料有存進去 ⇔ 事件一定會被發佈」。
/// 這是 Infrastructure 的技術資料表，不在 efpt.config.json 的 Tables 清單內，不會被 PowerTools 產生到 Domain。
/// </summary>
public sealed class OutboxMessage
{
    public Guid Id { get; private set; }
    /// <summary>事件型別，格式為「完整類別名稱, 組件名稱」。</summary>
    public string Type { get; private set; } = null!;
    public string Content { get; private set; } = null!;
    public DateTime OccurredOn { get; private set; }
    public DateTime? ProcessedOn { get; private set; }
    public int Attempts { get; private set; }
    public DateTime? NextAttemptOn { get; private set; }
    public string? LastError { get; private set; }

    private OutboxMessage() { }

    public static OutboxMessage Create(string type, string content, DateTime occurredOn) => new()
    {
        Id = Guid.NewGuid(),
        Type = type,
        Content = content,
        OccurredOn = occurredOn,
    };

    public void MarkProcessed(DateTime now)
    {
        ProcessedOn = now;
        LastError = null;
    }

    public void MarkFailed(string error, DateTime now, TimeSpan retryAfter)
    {
        Attempts++;
        LastError = error;
        NextAttemptOn = now.Add(retryAfter);
    }
}
