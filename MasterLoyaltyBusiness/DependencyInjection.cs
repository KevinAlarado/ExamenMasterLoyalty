using Microsoft.Extensions.DependencyInjection;
using MasterLoyaltyBusiness.Interfaces;
using MasterLoyaltyBusiness.Services;

namespace MasterLoyaltyBusiness;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        services.AddScoped<ITiendaService, TiendaService>();
        // services.AddScoped<IArticuloService, ArticuloService>();
        // services.AddScoped<IClienteService, ClienteService>();
        // services.AddScoped<ICarritoService, CarritoService>();
        // services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}