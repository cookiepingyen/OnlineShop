using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OnlineShop.Application.Common.Models
{
    /// <summary>非泛型介面，讓 Pipeline Behavior 不需要知道 T 也能判斷成功或失敗</summary>
    public interface IResultBase
    {
        bool IsSuccess { get; }
    }

    public class Result<T> : IResultBase
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public T? Value { get; }
        public Error Error { get; }

        private Result(bool isSuccess, T? value, Error error)
        {
            IsSuccess = isSuccess;
            Value = value;
            Error = error;
        }

        public static Result<T> Success(T value) => new(true, value, Error.None);
        public static Result<T> Failure(Error error) => new(false, default, error);
    }
}
