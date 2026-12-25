using Azure.Core;
using OnlineShop.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OnlineShop.Domain.Entities
{
    public partial class User
    {
        /// <summary>註冊新使用者。account 必須是已驗證過的 Email 值物件，確保寫入的帳號一定合法。</summary>
        public static User Register(Email account, string password, string name, string phone, string gender, string address)
        {

            User user = new User()
            {
                Account = account.Value,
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
