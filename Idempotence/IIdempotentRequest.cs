namespace netflix_clone_shared.Idempotence;

public interface IIdempotentRequest
{
    string RequestId { get; }
}