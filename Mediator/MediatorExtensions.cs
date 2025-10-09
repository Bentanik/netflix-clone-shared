namespace netflix_clone_shared.Mediator;

public static class MediatorExtensions
{
    public static IServiceCollection AddMediator(this IServiceCollection services, System.Reflection.Assembly assembly)
    {
        services.AddMediatR(config =>
                config.RegisterServicesFromAssemblies(assembly))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(IdempotencyBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>))
            .AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

        services.AddTransient<IMessageBus, MediatRMessageBus>();

        return services;
    }
}