namespace netflix_clone_shared.Idempotence;

public static class IdempotenceExtensions
{
    public static IServiceCollection AddIdempotenceRequest(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddSingleton<IRequestIdempotencyStore, InMemoryIdempotencyStore>();
        
        return services;
    }
}