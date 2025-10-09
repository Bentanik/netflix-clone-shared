namespace netflix_clone_shared.CQRS;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}