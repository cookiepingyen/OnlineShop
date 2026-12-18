using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Database
{
    public static class OnlineShopDBRegistration
    {
        public static void AddOnlineShopDBRegistration(this IServiceCollection collection, IConfiguration configuration)
        {
            collection.AddDbContext<DBContext>(x => x.UseSqlServer("Data Source=localhost;Initial Catalog=OnlineShop;User ID=yen;Password=cookie0429;Encrypt=True;trustservercertificate=True"));

        }


    }
}
