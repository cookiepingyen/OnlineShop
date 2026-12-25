using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Application.Contracts.Data
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 在資料庫交易中執行 operation。commitWhen 回傳 true 才 Commit，否則 Rollback；
        /// operation 拋出例外時一律 Rollback。若目前已在交易中，則直接加入外層交易。
        /// </summary>
        Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<Task<TResult>> operation,
            Func<TResult, bool> commitWhen,
            CancellationToken cancellationToken = default);
    }
}
