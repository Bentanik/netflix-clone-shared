namespace netflix_clone_shared.Behaviors;

public class ValidationPipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationPipelineBehavior(IEnumerable<IValidator<TRequest>> validators) =>
        _validators = validators;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var errors = _validators
            .Select(v => v.Validate(request))
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .Select(f => new Error<string>(f.PropertyName, f.ErrorMessage))
            .Distinct()
            .ToArray();

        if (errors.Length != 0)
        {
            // Check if TResponse is Result<T>
            if (typeof(TResponse).IsGenericType &&
                typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
            {
                var dataType = typeof(TResponse).GetGenericArguments()[0];

                // Get the Failure method from Result<T>
                var resultType = typeof(Result<>).MakeGenericType(dataType);
                var method = resultType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .FirstOrDefault(m => m.Name == nameof(Result<object>.Failure) && m.IsGenericMethod);

                if (method is not null)
                {
                    var generic = method.MakeGenericMethod(typeof(string));
                    var validationResult = generic.Invoke(null, new object?[] { errors })!;
                    return (TResponse)validationResult;
                }
            }

            var failures = errors.Select(e => new ValidationFailure(e.Code, e.Message));
            throw new ValidationException(failures);
        }

        return await next();
    }
}