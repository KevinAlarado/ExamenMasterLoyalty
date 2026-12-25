using MasterLoyaltyBusiness.DTOs.Tienda;

namespace MasterLoyaltyBusiness.Interfaces;

public interface ITiendaService
{
    Task<IReadOnlyList<TiendaDto>> GetAllAsync(CancellationToken ct = default);
    Task<TiendaDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TiendaDto> CreateAsync(CreateTiendaDto dto, CancellationToken ct = default);
    Task<TiendaDto?> UpdateAsync(int id, UpdateTiendaDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}