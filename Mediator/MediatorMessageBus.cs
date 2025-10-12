namespace netflix_clone_shared.Mediator;

public class MediatRMessageBus : IMessageBus
{
    private readonly ISender _sender;
    private readonly ILogger<MediatRMessageBus> _logger;

    public MediatRMessageBus(ISender sender, ILogger<MediatRMessageBus> logger)
    {
        _sender = sender;
        _logger = logger;
    }

    public async Task<Result<object>> Send(ICommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sender.Send(command, cancellationToken);
        }
        catch (FluentValidation.ValidationException vex)
        {
            var errors = vex.Errors.Select(e => new Error<string>("VALIDATION_ERROR", e.ErrorMessage));
            return Result<object>.Failure(errors);
        }
        catch (DomainException dex)
        {
            var errors = new[] { new Error<string>(dex.ErrorCode ?? "DOMAIN_ERROR", dex.Message) };
            return Result<object>.Failure(errors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MessageBus.Send(ICommand) failed for {CommandType}", command?.GetType().Name);
            var errors = new[] { new Error<string>("INTERNAL_ERROR", ex.Message) };
            return Result<object>.Failure(errors);
        }
    }

    public async Task<Result<TResponse>> Send<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sender.Send(command, cancellationToken);
        }
        catch (FluentValidation.ValidationException vex)
        {
            var errors = vex.Errors.Select(e => new Error<string>("VALIDATION_ERROR", e.ErrorMessage));
            return Result<TResponse>.Failure(errors);
        }
        catch (DomainException dex)
        {
            var errors = new[] { new Error<string>(dex.ErrorCode ?? "DOMAIN_ERROR", dex.Message) };
            return Result<TResponse>.Failure(errors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MessageBus.Send(ICommand<TResponse>) failed for {CommandType}", command?.GetType().Name);
            var errors = new[] { new Error<string>("INTERNAL_ERROR", ex.Message) };
            return Result<TResponse>.Failure(errors);
        }
    }

    public async Task<Result<TResponse>> Send<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sender.Send(query, cancellationToken);
        }
        catch (FluentValidation.ValidationException vex)
        {
            var errors = vex.Errors.Select(e => new Error<string>("VALIDATION_ERROR", e.ErrorMessage));
            return Result<TResponse>.Failure(errors);
        }
        catch (DomainException dex)
        {
            var errors = new[] { new Error<string>(dex.ErrorCode ?? "DOMAIN_ERROR", dex.Message) };
            return Result<TResponse>.Failure(errors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MessageBus.Send(IQuery<TResponse>) failed for {QueryType}", query?.GetType().Name);
            var errors = new[] { new Error<string>("INTERNAL_ERROR", ex.Message) };
            return Result<TResponse>.Failure(errors);
        }
    }
}
