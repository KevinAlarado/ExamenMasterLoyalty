using MasterLoyaltyData.Interfaces;
using MasterLoyaltyModel.DBContext;
using MasterLoyaltyModel.Models;
using Microsoft.EntityFrameworkCore;

namespace MasterLoyaltyData.Repositories;

public class ArticuloRepository : GenericRepository<Articulo>, IArticuloRepository
{
    public ArticuloRepository(MasterLoyaltyContext context) : base(context) { }

    public async Task<Articulo?> GetByCodigoAsync(string codigo, CancellationToken ct = default) =>
        await _dbSet.FirstOrDefaultAsync(a => a.Codigo == codigo, ct);

    public async Task<Articulo?> GetWithTiendasAsync(int id, CancellationToken ct = default) =>
        await _dbSet.AsNoTracking()
            .Include(a => a.ArticuloTienda)
                .ThenInclude(at => at.Tienda)
            .FirstOrDefaultAsync(a => a.ArticuloId == id, ct);

    public async Task<bool> CodigoExistsAsync(string codigo, int? excludeId = null, CancellationToken ct = default) =>
        await _dbSet.AnyAsync(a => a.Codigo == codigo && (excludeId == null || a.ArticuloId != excludeId), ct);
}