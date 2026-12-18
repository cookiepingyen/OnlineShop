using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Application.Contracts.Data.Repositories;
using OnlineShop.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Infrastructure
{
    public static class OnlineShopInfraRegistration
    {

        public static void AddOnlineShopInfrastructureRegistration(this IServiceCollection collection, IConfiguration configuration)
        {
            collection.AddScoped<IProductSpuRepository, ProductSpuRepository>();
            collection.AddScoped<IUserRepository, UserRepository>();
            collection.AddScoped<IValidationTokenRepository, ValidationTokenRepository>();
        }
    }
}
