using Application.Wrapper;
using Domain.Exceptions;

namespace WebApi.middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DomainException ex)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(
                    ApiResponse<string>.FailureResult(ex.Message, 400));
            }
            catch (Exception)
            {
                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(
                    ApiResponse<string>.FailureResult("Internal Server Error", 500));
            }
        }
    }
}
