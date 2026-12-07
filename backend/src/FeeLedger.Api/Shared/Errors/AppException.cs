namespace FeeLedger.Api.Shared.Errors;

/// <summary>A failure the user can understand. The message is shown in the UI as it is.</summary>
public sealed class AppException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;

    public static AppException BadRequest(string message) => new(StatusCodes.Status400BadRequest, message);

    public static AppException NotFound(string message) => new(StatusCodes.Status404NotFound, message);

    public static AppException Conflict(string message) => new(StatusCodes.Status409Conflict, message);

    public static AppException Unprocessable(string message) => new(StatusCodes.Status422UnprocessableEntity, message);
}
