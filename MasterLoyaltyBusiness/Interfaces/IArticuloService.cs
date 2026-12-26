using MasterLoyaltyBusiness.DTOs.Articulo;

namespace MasterLoyaltyBusiness.Interfaces;

public interface IArticuloService
{
    Task<IReadOnlyList<ArticuloDto>> GetAllAsync(CancellationToken ct = default);
    Task<ArticuloDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ArticuloConTiendasDto?> GetWithTiendasAsync(int id, CancellationToken ct = default);
    Task<ArticuloDto> CreateAsync(CreateArticuloDto dto, CancellationToken ct = default);
    Task<ArticuloDto?> UpdateAsync(int id, UpdateArticuloDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}