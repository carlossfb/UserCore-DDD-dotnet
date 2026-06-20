using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Middleware;
using Microsoft.Azure.Functions.Worker.Http;
using Shared;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;

namespace UserCore.Host.Middleware;

public class GlobalExceptionHandler : IFunctionsWorkerMiddleware
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (DomainException ex)
        {
            await HandleExceptionAsync(context, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, HttpStatusCode.InternalServerError, "Internal Server Error");
            _logger.LogError(ex.ToString());
        }
    }

    private static async Task HandleExceptionAsync(FunctionContext context, HttpStatusCode statusCode, string message)
    {
        var httpContext = context.GetHttpContext();
        if (httpContext == null)
            return;

        httpContext.Response.StatusCode = (int)statusCode;
        httpContext.Response.ContentType = "application/json";

        var error = new { code = (int)statusCode, message, timestamp = DateTime.UtcNow };

        await httpContext.Response.WriteAsync(JsonSerializer.Serialize(error));
    }
}