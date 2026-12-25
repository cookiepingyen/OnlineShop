using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Contracts.Data;

namespace OnlineShop.Application.Common.Behaviors
{
    /// <summary>
    /// 所有 MediatR Request 一律包在資料庫交易中執行：
    /// Handler 回傳失敗的 Result 或拋出例外 → Rollback；其他情況 → Commit。
    /// </summary>
    public sealed class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly IUnitOfWork unitOfWork;

        public TransactionBehavior(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            return unitOfWork.ExecuteInTransactionAsync(
                operation: () => next(),
                commitWhen: response => response is not IResultBase result || result.IsSuccess,
                cancellationToken);
        }
    }
}
