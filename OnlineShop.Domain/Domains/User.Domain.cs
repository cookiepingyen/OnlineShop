using Azure.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OnlineShop.Domain.Entities
{
    public partial class User
    {
        public static User Register(string account, string password, string name, string phone, string gender, string address)
        {

            User user = new User()
            {
                Account = account,
                Name = name,
                Phone = phone,
                Gender = gender,
                Address = address,
            };

            user._accounts.Add(OnlineShop.Domain.Entities.Account.CreateLocal(account, password));

            return user;
        }

        public void Activate()
        {
            this.IsActive = true;
        }
    }
}
