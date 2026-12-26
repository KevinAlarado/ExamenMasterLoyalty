using MasterLoyaltyModel.Models;

namespace MasterLoyaltyData.Interfaces;

public interface IClienteRepository : IGenericRepository<Cliente>
{
    Task<Cliente?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<Cliente?> GetWithArticulosAsync(int id, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, int? excludeClienteId = null, CancellationToken ct = default);
}