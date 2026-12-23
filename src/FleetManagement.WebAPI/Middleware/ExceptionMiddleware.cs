using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
namespace FleetManagement.WebAPI.Middleware;
public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        { logger.LogDebug("Request cancelled by client"); }
        catch (Exception ex)
        {
            if (context.Response.HasStarted) throw;
            var (status, title) = ex switch
            {
                SqlException { Number: 2601 or 2627 } => (409, "A record with this identifier already exists."),
                _ => (500, "An unexpected error occurred.")
            };
            if (status == 500) logger.LogError(ex, "Unhandled request failure: {TraceId}", context.TraceIdentifier);
            else logger.LogWarning("Duplicate record: {TraceId}", context.TraceIdentifier);
            context.Response.Clear();
            context.Response.StatusCode = status;
            var problem = new ProblemDetails { Status = status, Title = title,
                Instance = context.Request.Path };
            problem.Extensions["traceId"] = context.TraceIdentifier;
            await context.Response.WriteAsJsonAsync(problem, options: null,
                contentType: "application/problem+json", cancellationToken: context.RequestAborted);
        }
    }
}
