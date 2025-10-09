namespace netflix_clone_shared.Results;

public class Success : Result
{
    public string Code { get; }
    public string Message { get; }

    internal Success(string code, string message)
    {
        IsSuccess = true;
        Code = code;
        Message = message;
    }
}