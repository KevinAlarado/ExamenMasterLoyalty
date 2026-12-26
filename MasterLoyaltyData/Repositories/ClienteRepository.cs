using MasterLoyaltyData.Interfaces;
using MasterLoyaltyModel.DBContext;
using MasterLoyaltyModel.Models;
using Microsoft.EntityFrameworkCore;

namespace MasterLoyaltyData.Repositories;

public class ClienteRepository : GenericRepository<Cliente>, IClienteRepository
{
    public ClienteRepository(MasterLoyaltyContext context) : base(context) { }

    public async Task<Cliente?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        await _dbSet.FirstOrDefaultAsync(c => c.Email == email, ct);

    public async Task<Cliente?> GetWithArticulosAsync(int id, CancellationToken ct = default) =>
        await _dbSet.AsNoTracking()
            .Include(c => c.ClienteArticulos)
                .ThenInclude(ca => ca.Articulo)
            .FirstOrDefaultAsync(c => c.ClienteId == id, ct);

    public async Task<bool> EmailExistsAsync(string email, int? excludeClienteId = null, CancellationToken ct = default) =>
        await _dbSet.AnyAsync(c => c.Email == email && (excludeClienteId == null || c.ClienteId != excludeClienteId), ct);
}