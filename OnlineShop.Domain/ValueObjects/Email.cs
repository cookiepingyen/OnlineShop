using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace OnlineShop.Domain.ValueObjects
{
    /// <summary>
    /// Email 值物件：建立後不可變，且一定是通過驗證、已正規化（去除前後空白、轉小寫）的 Email。
    /// 以值比較相等：兩個 Email 的 Value 相同即視為相同。
    /// </summary>
    public sealed record Email
    {
        // 對應資料庫 User.account / Account.providerEmail 欄位長度 nvarchar(50)
        public const int MaxLength = 50;

        // 本地部分@網域.頂級網域，且不含空白或多個 @
        private static readonly Regex Pattern = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant,
            TimeSpan.FromMilliseconds(250));

        public string Value { get; }

        private Email(string value)
        {
            Value = value;
        }

        /// <summary>驗證並建立 Email。驗證失敗時回傳 false，並由 error 提供原因。</summary>
        public static bool TryCreate(
            string? input,
            [NotNullWhen(true)] out Email? email,
            [NotNullWhen(false)] out string? error)
        {
            email = null;

            if (string.IsNullOrWhiteSpace(input))
            {
                error = "Email 不可為空白";
                return false;
            }

            string normalized = input.Trim().ToLowerInvariant();

            if (normalized.Length > MaxLength)
            {
                error = $"Email 長度不可超過 {MaxLength} 個字元";
                return false;
            }

            if (!Pattern.IsMatch(normalized))
            {
                error = "Email 格式不正確";
                return false;
            }

            email = new Email(normalized);
            error = null;
            return true;
        }

        public override string ToString() => Value;
    }
}
