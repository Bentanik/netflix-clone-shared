namespace netflix_clone_shared.Idempotence;

public interface IRequestIdempotencyStore
{
    Task<bool> ExistsAsync(string requestId, CancellationToken cancellationToken = default);
    Task SaveAsync(string requestId, CancellationToken cancellationToken = default);
}
