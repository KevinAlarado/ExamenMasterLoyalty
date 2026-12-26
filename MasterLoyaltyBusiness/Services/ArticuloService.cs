using MasterLoyaltyBusiness.DTOs.Articulo;
using MasterLoyaltyBusiness.Interfaces;
using MasterLoyaltyData.Interfaces;
using MasterLoyaltyModel.Models;

namespace MasterLoyaltyBusiness.Services;

public class ArticuloService : IArticuloService
{
    private readonly IArticuloRepository _repo;
    private readonly ITiendaRepository _tiendaRepo;

    public ArticuloService(IArticuloRepository repo, ITiendaRepository tiendaRepo)
    {
        _repo = repo;
        _tiendaRepo = tiendaRepo;
    }

    public async Task<IReadOnlyList<ArticuloDto>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _repo.GetAllAsync(ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<ArticuloDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var a = await _repo.GetByIdAsync(id, ct);
        return a is null ? null : ToDto(a);
    }

    public async Task<ArticuloConTiendasDto?> GetWithTiendasAsync(int id, CancellationToken ct = default)
    {
        var a = await _repo.GetWithTiendasAsync(id, ct);
        if (a is null) return null;

        var tiendas = a.ArticuloTienda.Select(at => new ArticuloTiendaDto(
            at.TiendaId,
            at.Tienda.Sucursal,
            at.Tienda.Direccion,
            at.Stock,
            at.Precio,
            at.Fecha)).ToList();

        return new ArticuloConTiendasDto(ToDto(a), tiendas);
    }

    public async Task<ArticuloDto> CreateAsync(CreateArticuloDto dto, CancellationToken ct = default)
    {
        if (await _repo.CodigoExistsAsync(dto.Codigo, null, ct))
            throw new InvalidOperationException($"Ya existe un artículo con código '{dto.Codigo}'.");

        var entity = new Articulo
        {
            Codigo = dto.Codigo,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            Imagen = dto.Imagen,
            Stock = dto.Stock,
            IsActive = true
        };

        if (dto.Tiendas is { Count: > 0 })
        {
            foreach (var t in dto.Tiendas)
            {
                var tienda = await _tiendaRepo.GetByIdAsync(t.TiendaId, ct)
                    ?? throw new InvalidOperationException($"Tienda {t.TiendaId} no existe.");

                entity.ArticuloTienda.Add(new ArticuloTienda
                {
                    TiendaId = t.TiendaId,
                    Stock = t.Stock,
                    Precio = t.Precio ?? dto.Precio,
                    Fecha = DateTime.UtcNow
                });
            }
        }

        await _repo.AddAsync(entity, ct);
        return ToDto(entity);
    }

    public async Task<ArticuloDto?> UpdateAsync(int id, UpdateArticuloDto dto, CancellationToken ct = default)
    {
        var entity = await _repo.GetWithTiendasAsync(id, ct);
        if (entity is null) return null;

        if (await _repo.CodigoExistsAsync(dto.Codigo, id, ct))
            throw new InvalidOperationException($"Ya existe otro artículo con código '{dto.Codigo}'.");

        entity.Codigo = dto.Codigo;
        entity.Descripcion = dto.Descripcion;
        entity.Precio = dto.Precio;
        entity.Imagen = dto.Imagen;
        entity.Stock = dto.Stock;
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

    private static ArticuloDto ToDto(Articulo a) =>
        new(a.ArticuloId, a.Codigo, a.Descripcion, a.Precio, a.Imagen, a.Stock, a.IsActive);
}