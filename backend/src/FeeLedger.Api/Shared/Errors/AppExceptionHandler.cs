using Microsoft.AspNetCore.Diagnostics;
using Npgsql;

namespace FeeLedger.Api.Shared.Errors;

/// <summary>Turns every exception into a ProblemDetails response.</summary>
public sealed class AppExceptionHandler(IProblemDetailsService problemDetails, ILogger<AppExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, message) = exception switch
        {
            AppException app => (app.StatusCode, app.Message),
            BadHttpRequestException bad => (bad.StatusCode, "The request is not valid."),
            _ when IsDatabaseUnavailable(exception) =>
                (StatusCodes.Status503ServiceUnavailable, "Cannot reach the database. Please try again shortly."),
            _ => (StatusCodes.Status500InternalServerError, "Something went wrong on the server. Please try again.")
        };

        if (status >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Request failed");
        }

        context.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = { Status = status, Title = message }
        });
    }

    // EF Core wraps connection failures, so look through the whole exception chain.
    private static bool IsDatabaseUnavailable(Exception? exception)
    {
        for (; exception is not null; exception = exception.InnerException)
        {
            if (exception is NpgsqlException { IsTransient: true })
            {
                return true;
            }
        }

        return false;
    }
}
