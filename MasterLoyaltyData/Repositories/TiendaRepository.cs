using MasterLoyaltyData.Interfaces;
using MasterLoyaltyModel.DBContext;
using MasterLoyaltyModel.Models;
using Microsoft.EntityFrameworkCore;

namespace MasterLoyaltyData.Repositories;

public class TiendaRepository : GenericRepository<Tienda>, ITiendaRepository
{
    public TiendaRepository(MasterLoyaltyContext context) : base(context) { }

    public async Task<Tienda?> GetBySucursalAsync(string sucursal, CancellationToken ct = default) =>
        await _dbSet.FirstOrDefaultAsync(t => t.Sucursal == sucursal, ct);

    public async Task<Tienda?> GetWithArticulosAsync(int id, CancellationToken ct = default) =>
        await _dbSet.AsNoTracking()
            .Include(t => t.ArticuloTienda)
                .ThenInclude(at => at.Articulo)
            .FirstOrDefaultAsync(t => t.TiendaId == id, ct);
}