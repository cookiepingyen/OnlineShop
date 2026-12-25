using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Application.Common.Behaviors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Application
{
    public static class OnlineShopAppRegistration
    {
        public static void AddOnlineShopApplicationRegistration(this IServiceCollection collection, IConfiguration configuration)
        {
            collection.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(OnlineShopAppRegistration).Assembly);
                cfg.AddOpenBehavior(typeof(TransactionBehavior<,>));
            });

        }
    }
}
