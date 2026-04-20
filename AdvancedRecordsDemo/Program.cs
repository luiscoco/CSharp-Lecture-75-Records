Console.WriteLine("Advanced Records Demo");
Console.WriteLine("---------------------");

// Records are a great fit for immutable message-like data.
// API responses are a good example because they often represent a fixed result
// that should not change after it has been created.

var successResponse = new SuccessResponse<CourseSummary>(
    new CourseSummary("Understanding Records", 24));

var errorResponse = new ErrorResponse(
    "VALIDATION_001",
    "The requested course id was not found.");

Console.WriteLine("Raw response objects:");
Console.WriteLine(successResponse);
Console.WriteLine(errorResponse);

Console.WriteLine();
Console.WriteLine("Processed with pattern matching:");
Console.WriteLine(ProcessResponse(successResponse));
Console.WriteLine(ProcessResponse(errorResponse));

string ProcessResponse(object response) =>
    response switch
    {
        SuccessResponse<CourseSummary> success =>
            $"SUCCESS: Course '{success.Payload.Title}' currently has {success.Payload.StudentCount} students.",
        ErrorResponse error =>
            $"ERROR {error.ErrorCode}: {error.Message}",
        _ =>
            "Unknown response type."
    };

public record CourseSummary(string Title, int StudentCount);

public abstract record ApiResponse<T>(DateTime CreatedAtUtc);

public record SuccessResponse<T>(T Payload, DateTime CreatedAtUtc) : ApiResponse<T>(CreatedAtUtc)
{
    public SuccessResponse(T payload) : this(payload, DateTime.UtcNow)
    {
    }
}

public record ErrorResponse(string ErrorCode, string Message, DateTime CreatedAtUtc) : ApiResponse<string>(CreatedAtUtc)
{
    public ErrorResponse(string errorCode, string message) : this(errorCode, message, DateTime.UtcNow)
    {
    }
}
