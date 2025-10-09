namespace netflix_clone_shared.RequestContext;

public interface IRequestContext
{
    string? GetIdempotencyKey();
}