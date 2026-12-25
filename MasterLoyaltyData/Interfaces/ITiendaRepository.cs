
using MasterLoyaltyModel.Models;

namespace MasterLoyaltyData.Interfaces;

public interface ITiendaRepository : IGenericRepository<Tienda>
{
    Task<Tienda?> GetBySucursalAsync(string sucursal, CancellationToken ct = default);
    Task<Tienda?> GetWithArticulosAsync(int id, CancellationToken ct = default);
}