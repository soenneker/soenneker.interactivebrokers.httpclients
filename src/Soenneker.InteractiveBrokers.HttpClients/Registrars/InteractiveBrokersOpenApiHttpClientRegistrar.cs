using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.InteractiveBrokers.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.InteractiveBrokers.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class InteractiveBrokersOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="InteractiveBrokersOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddInteractiveBrokersOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IInteractiveBrokersOpenApiHttpClient, InteractiveBrokersOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="InteractiveBrokersOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddInteractiveBrokersOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IInteractiveBrokersOpenApiHttpClient, InteractiveBrokersOpenApiHttpClient>();

        return services;
    }
}
