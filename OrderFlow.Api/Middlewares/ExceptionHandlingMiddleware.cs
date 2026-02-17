using Orders.Application.Exceptions;
using System.Net;
using System.Text.Json;

namespace OrderFlow.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next,ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(ex, "Unhandled exception occurred");

            if (ex is AppException appEx)
            {
                context.Response.StatusCode = appEx.StatusCode;
            }
            else
            {
                context.Response.StatusCode = 500;
            }

            context.Response.ContentType = "application/json";

            var response = new
            {
                message = "Something went wrong",
                details = ex.Message
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}
