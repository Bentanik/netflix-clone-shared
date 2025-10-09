namespace netflix_clone_shared.RequestContext;

public static class RequestContextExtension
{
    public static IServiceCollection RegisterRequestContextServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<HttpRequestContext>();
        services.AddScoped<IRequestContext>(sp =>
        {
            var http = sp.GetService<HttpRequestContext>();
            return new CompositeRequestContext(http);
        });
        return services;
    }
}
