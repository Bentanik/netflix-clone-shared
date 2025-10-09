namespace netflix_clone_shared.Mediator;

public static class MediatorExtensions
{
    public static IServiceCollection AddMediator(this IServiceCollection services, AssemblyReference assemblyReference)
    {
        var assembly = assemblyReference.GetType().Assembly;

        services.AddMediatR(config =>
                config.RegisterServicesFromAssemblies(assembly))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(IdempotencyBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>))
            .AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

        return services;
    }
}