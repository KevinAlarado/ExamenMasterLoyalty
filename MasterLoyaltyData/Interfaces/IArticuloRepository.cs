using MasterLoyaltyModel.Models;

namespace MasterLoyaltyData.Interfaces;

public interface IArticuloRepository : IGenericRepository<Articulo>
{
    Task<Articulo?> GetByCodigoAsync(string codigo, CancellationToken ct = default);
    Task<Articulo?> GetWithTiendasAsync(int id, CancellationToken ct = default);
    Task<bool> CodigoExistsAsync(string codigo, int? excludeId = null, CancellationToken ct = default);
}