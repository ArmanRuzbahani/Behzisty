using FluentValidation;
using System.Net;
using System.Text.Json;

namespace Participation.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                var response = new
                {
                    Success = false,
                    Message = "Validation Failed",
                    Errors = ex.Errors
                        .Select(e => e.ErrorMessage)
                        .ToList()
                };

                context.Response.ContentType = "application/json";

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response));
            }
        }
    }
}