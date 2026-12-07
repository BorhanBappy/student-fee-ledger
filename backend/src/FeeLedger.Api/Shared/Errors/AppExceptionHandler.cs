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
            BadHttpRequestException bad => (bad.StatusCode, "পাঠানো তথ্য ঠিক নেই।"),
            _ when IsDatabaseUnavailable(exception) =>
                (StatusCodes.Status503ServiceUnavailable, "Database-এ পৌঁছানো যাচ্ছে না। একটু পরে আবার চেষ্টা করুন।"),
            _ => (StatusCodes.Status500InternalServerError, "Server-এ সমস্যা হয়েছে। আবার চেষ্টা করুন।")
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
