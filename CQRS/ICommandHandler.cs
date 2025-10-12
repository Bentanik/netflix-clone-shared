namespace netflix_clone_shared.CQRS;

public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand, Result<object>>
    where TCommand : ICommand
{
}

public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse>
{
}