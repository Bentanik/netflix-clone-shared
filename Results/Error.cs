namespace netflix_clone_shared.Results;

public class Error<T>
{
    public string Code { get; }
    public string Message { get; }
    public T? Data { get; }

    public Error(string code, string message, T? data = default)
    {
        Code = code;
        Message = message;
        Data = data;
    }
}