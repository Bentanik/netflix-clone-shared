namespace netflix_clone_shared.CQRS;

public interface ICommand : IRequest<Result<object>>
{
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}