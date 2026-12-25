using OnlineShop.Domain.ValueObjects;

namespace OnlineShop.Domain.Entities
{
    public partial class Account
    {
        /// <summary>建立本地帳號（帳號 + 密碼登入）。UserId 由 User 聚合透過 navigation 在存檔時自動帶入。</summary>
        public static Account CreateLocal(Email email, string passwordHash)
        {
            return new Account()
            {
                Password = passwordHash,
                Provider = "local",
                ProviderEmail = email.Value,
            };
        }
    }
}
