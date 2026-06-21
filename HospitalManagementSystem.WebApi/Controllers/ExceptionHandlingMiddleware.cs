using System.Net;
using System.Text.Json;
using HospitalManagementSystem.BLL.Exceptions;

namespace HospitalManagementSystem.WebApi.Controllers
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                _logger.LogError(ex, "An unhandled exception occurred.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = new
            {
                success = false,
                message = exception.Message,
                errors = (object?)null
            };

            context.Response.StatusCode = exception switch
            {
                NotFoundException => (int)HttpStatusCode.NotFound,
                BLL.Exceptions.ValidationException => (int)HttpStatusCode.BadRequest,
                ConflictException => (int)HttpStatusCode.Conflict,
                BusinessRuleException => (int)HttpStatusCode.UnprocessableEntity,
                _ => (int)HttpStatusCode.InternalServerError
            };

            if (exception is BLL.Exceptions.ValidationException validationEx)
            {
                var validationResponse = new
                {
                    success = false,
                    message = exception.Message,
                    errors = validationEx.Errors
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(validationResponse));
                return;
            }

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
