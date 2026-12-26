using Microsoft.Extensions.DependencyInjection;
using MasterLoyaltyBusiness.Interfaces;
using MasterLoyaltyBusiness.Services;

namespace MasterLoyaltyBusiness;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        services.AddScoped<ITiendaService, TiendaService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IArticuloService, ArticuloService>();
        services.AddScoped<ICarritoService, CarritoService>();
        return services;
    }
}