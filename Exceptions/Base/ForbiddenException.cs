namespace netflix_clone_shared.Exceptions.Base;

public abstract class ForbiddenException : DomainException
{
    protected ForbiddenException(string message, string? errorCode = null)
        : base("Forbidden", message, errorCode)
    {
    }
}