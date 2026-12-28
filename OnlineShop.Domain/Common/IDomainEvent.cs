using MediatR;

namespace OnlineShop.Domain.Common
{
    /// <summary>
    /// 領域事件：由 Domain Model 在狀態改變時發出。
    /// 存檔時會被寫進 OutboxMessages，交易 Commit 後由背景服務發佈給對應的 INotificationHandler。
    /// 事件會序列化成 JSON，所以屬性請只放 ID、字串、數字這類簡單值。
    /// </summary>
    public interface IDomainEvent : INotification
    {
    }
}
