using MasterLoyaltyBusiness.DTOs.Tienda;
using MasterLoyaltyBusiness.Interfaces;
using MasterLoyaltyData.Interfaces;
using MasterLoyaltyModel.Models;

namespace MasterLoyaltyBusiness.Services;

public class TiendaService : ITiendaService
{
    private readonly ITiendaRepository _repo;
    public TiendaService(ITiendaRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<TiendaDto>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _repo.GetAllAsync(ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<TiendaDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var t = await _repo.GetByIdAsync(id, ct);
        return t is null ? null : ToDto(t);
    }

    public async Task<TiendaDto> CreateAsync(CreateTiendaDto dto, CancellationToken ct = default)
    {
        // Regla de negocio: sucursal única
        if (await _repo.ExistsAsync(t => t.Sucursal == dto.Sucursal, ct))
            throw new InvalidOperationException($"Ya existe una tienda con sucursal '{dto.Sucursal}'.");

        var entity = new Tienda { Sucursal = dto.Sucursal, Direccion = dto.Direccion };
        await _repo.AddAsync(entity, ct);
        return ToDto(entity);
    }

    public async Task<TiendaDto?> UpdateAsync(int id, UpdateTiendaDto dto, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        if (entity is null) return null;

        if (await _repo.ExistsAsync(t => t.Sucursal == dto.Sucursal && t.TiendaId != id, ct))
            throw new InvalidOperationException($"Ya existe otra tienda con sucursal '{dto.Sucursal}'.");

        entity.Sucursal = dto.Sucursal;
        entity.Direccion = dto.Direccion;
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(entity, ct);
        return ToDto(entity);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        if (entity is null) return false;
        await _repo.DeleteAsync(entity, ct);
        return true;
    }

    private static TiendaDto ToDto(Tienda t) => new(t.TiendaId, t.Sucursal, t.Direccion, t.IsActive);
}