namespace OnlineShop.Domain.Common
{
    /// <summary>
    /// 需要發出領域事件的 Entity 繼承這個類別（在 Domains/*.Domain.cs 的 partial class 宣告即可，
    /// 不需要修改 T4 產生的檔案）。
    /// </summary>
    public abstract class Entity
    {
        // 沒有對應的屬性，EF Core 不會把它當成欄位或 navigation
        private readonly List<IDomainEvent> domainEvents = new();

        protected void RaiseDomainEvent(IDomainEvent domainEvent)
        {
            ArgumentNullException.ThrowIfNull(domainEvent);
            domainEvents.Add(domainEvent);
        }

        /// <summary>取出並清空目前累積的事件，由 Infrastructure 在存檔時呼叫。</summary>
        public IReadOnlyList<IDomainEvent> DequeueDomainEvents()
        {
            var events = domainEvents.ToList();
            domainEvents.Clear();
            return events;
        }
    }
}
