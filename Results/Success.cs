namespace netflix_clone_shared.Results;

public sealed class Success<T> : Result<T>
{
    public string Code { get; }
    public string Message { get; }
    public T? Data { get; }

    internal Success(T? data, string code, string message)
    {
        IsSuccess = true;
        Data = data;
        Code = code;
        Message = message;
    }
}