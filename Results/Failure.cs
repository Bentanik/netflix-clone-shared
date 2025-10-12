namespace netflix_clone_shared.Results;

public sealed class Failure<T> : Result<T>
{
    public IReadOnlyList<Error<object>> Errors { get; }

    internal Failure(IEnumerable<Error<object>> errors)
    {
        IsSuccess = false;
        Errors = errors.ToList();
    }
}