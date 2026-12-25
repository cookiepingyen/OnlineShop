using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Common.Models;

namespace OnlineShop.Presentation.Common
{
    public static class ResultExtensions
    {
        /// <summary>
        /// 依 ErrorType 轉成對應的 HTTP 狀態碼，並以 ProblemDetails（RFC 7807）格式回傳。
        /// </summary>
        public static IActionResult ToProblem(this ControllerBase controller, Error error)
        {
            int statusCode = error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };

            return controller.Problem(statusCode: statusCode, title: error.Code, detail: error.Message);
        }
    }
}
