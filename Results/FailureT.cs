namespace netflix_clone_shared.Results;

public class Failure<T> : Result<T>
{
    public IReadOnlyList<Error> Errors { get; }

    internal Failure(IEnumerable<Error> errors)
    {
        IsSuccess = false;
        Errors = [.. errors];
    }
}