using MasterLoyaltyBusiness.DTOs.Cliente;

namespace MasterLoyaltyBusiness.Interfaces;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteDto>> GetAllAsync(CancellationToken ct = default);
    Task<ClienteDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ClienteConArticulosDto?> GetWithArticulosAsync(int id, CancellationToken ct = default);
    Task<ClienteDto> CreateAsync(CreateClienteDto dto, CancellationToken ct = default);
    Task<ClienteDto?> UpdateAsync(int id, UpdateClienteDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}