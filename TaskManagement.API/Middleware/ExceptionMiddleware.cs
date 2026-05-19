using System.Net;
using System.Text.Json;
using TaskManagement.Application.Exceptions;

namespace TaskManagement.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            HttpStatusCode statusCode;
            object response;

            switch (ex)
            {
                case UnauthorizedException:
                    statusCode = HttpStatusCode.Unauthorized;
                    response = new { message = ex.Message };
                    break;

                case NotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    response = new { message = ex.Message };
                    break;

                default:
                    statusCode = HttpStatusCode.InternalServerError;
                    response = new { message = "Something went wrong" };
                    break;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}

