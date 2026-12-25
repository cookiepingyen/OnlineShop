namespace OnlineShop.Application.Common.Exceptions
{
    /// <summary>
    /// 寫入資料時違反唯一性限制（例如唯一索引）。
    /// 由 Infrastructure 將資料庫的錯誤轉換成此例外，讓 Application 層不必依賴特定資料庫的例外型別。
    /// </summary>
    public sealed class UniqueConstraintViolationException : Exception
    {
        public UniqueConstraintViolationException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
