using System.Net;
using System.Text.Json;

namespace HospitalManagementSystem.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = new
            {
                status = (int)HttpStatusCode.InternalServerError,
                message = "An unexpected error occurred while processing your request. Please try again later.",
                error = exception is KeyNotFoundException ? "Resource not found"
                      : exception is ArgumentException ? "Invalid argument provided"
                      : exception is InvalidOperationException ? exception.Message
                      : "InternalServerError"
            };

            context.Response.StatusCode = exception switch
            {
                KeyNotFoundException => (int)HttpStatusCode.NotFound,
                ArgumentException => (int)HttpStatusCode.BadRequest,
                UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                InvalidOperationException => (int)HttpStatusCode.BadRequest,
                _ => (int)HttpStatusCode.InternalServerError
            };

            var json = JsonSerializer.Serialize(new
            {
                status = context.Response.StatusCode,
                message = exception switch
                {
                    KeyNotFoundException => exception.Message,
                    ArgumentException => exception.Message,
                    UnauthorizedAccessException => "Access denied.",
                    InvalidOperationException => exception.Message,
                    _ => "An unexpected error occurred. Please contact system administrator."
                }
            });

            await context.Response.WriteAsync(json);
        }
    }
}
