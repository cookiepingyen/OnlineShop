using Microsoft.EntityFrameworkCore;
using OnlineShop.Infrastructure.Persistence.Outbox;

namespace OnlineShop.Infrastructure.Persistence;

// 手寫的 partial class：Outbox 資料表的對應設定。DBContext.cs 重新產生時不會影響這裡。
public partial class DBContext
{
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.ToTable("OutboxMessages");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).HasMaxLength(500);
            entity.Property(e => e.Content);
            entity.Property(e => e.LastError);
        });
    }
}
