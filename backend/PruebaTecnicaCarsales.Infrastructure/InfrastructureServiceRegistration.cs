using Microsoft.Extensions.DependencyInjection;
using PruebaTecnicaCarsales.Application.Contracts.Persistence;
using PruebaTecnicaCarsales.Infrastructure.Services;

namespace PruebaTecnicaCarsales.Infrastructure;


public static class InfrastructureServiceRegistration
{
    
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddHttpClient<IRickAndMortyService, RickAndMortyService>();
        return services;
    }
}