namespace netflix_clone_shared.Results;

public abstract class Result<T>
{
    public bool IsSuccess { get; protected set; }
    public bool IsFailure => !IsSuccess;

    public static Success<T> Success(T? data = default, string code = "200", string message = "Success")
        => new(data, code, message);

    public static Failure<T> Failure<TError>(IEnumerable<Error<TError>> errors)
    {
        var convertedErrors = errors.Select(e => new Error<object>(e.Code, e.Message, e.Data));
        return new Failure<T>(convertedErrors);
    }
}

// Helper class for Result without generic (Result instead of Result<object>)
public static class Result
{
    public static Success<object> Success(string code = "200", string message = "Success")
        => Result<object>.Success(null, code, message);

    public static Failure<object> Failure<TError>(IEnumerable<Error<TError>> errors)
        => Result<object>.Failure(errors);
}