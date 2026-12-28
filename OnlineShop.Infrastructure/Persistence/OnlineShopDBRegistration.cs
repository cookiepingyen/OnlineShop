using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Application.Contracts.Data;
using OnlineShop.Infrastructure.Persistence.Outbox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Infrastructure.Persistence
{
    public static class OnlineShopDBRegistration
    {
        public static void AddOnlineShopDBRegistration(this IServiceCollection collection, IConfiguration configuration)
        {
            collection.AddSingleton<DomainEventsToOutboxInterceptor>();
            collection.AddSingleton<OutboxSignal>();
            // 【可選】Commit 後立即叫醒 OutboxProcessor。拿掉這行與下方 AddInterceptors 中的 OutboxWakeUpInterceptor，就回到每 2 秒輪詢
            collection.AddSingleton<OutboxWakeUpInterceptor>();
            collection.AddDbContext<DBContext>((sp, x) => x.UseSqlServer("Data Source=localhost;Initial Catalog=OnlineShop;User ID=yen;Password=cookie0429;Encrypt=True;trustservercertificate=True")
                .AddInterceptors(
                    sp.GetRequiredService<DomainEventsToOutboxInterceptor>(),
                    sp.GetRequiredService<OutboxWakeUpInterceptor>()));   // 【可選】順序要在 DomainEventsToOutboxInterceptor 之後
            collection.AddScoped<IUnitOfWork>(x => x.GetService<DBContext>());

            // 背景發佈 Outbox 內的領域事件（只有在有 Host 的進入點，例如 Web API、Worker，才會啟動）
            collection.AddHostedService<OutboxProcessor>();
        }


    }
}
