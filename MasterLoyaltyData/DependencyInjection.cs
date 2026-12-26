
using MasterLoyaltyData.Interfaces;
using MasterLoyaltyData.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace MasterLoyaltyData;

public static class DependencyInjection
{
    public static IServiceCollection AddDataLayer(this IServiceCollection services)
    {
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<ITiendaRepository, TiendaRepository>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IArticuloRepository, ArticuloRepository>();
        services.AddScoped<ICarritoRepository, CarritoRepository>();

        return services;
    }
}