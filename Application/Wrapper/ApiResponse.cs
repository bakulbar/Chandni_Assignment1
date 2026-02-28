using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Wrapper
{
    public class ApiResponse<T>
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;
        public T? Data { get; init; }
        public int StatusCode { get; init; }

        public static ApiResponse<T> SuccessResult(
            T data,
            string message = "Success",
            int statusCode = 200)
            => new()
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = statusCode
            };

        public static ApiResponse<T> FailureResult(
            string message,
            int statusCode = 400)
            => new()
            {
                Success = false,
                Message = message,
                Data = default,
                StatusCode = statusCode
            };
    }
}
