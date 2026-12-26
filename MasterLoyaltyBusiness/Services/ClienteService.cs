using MasterLoyaltyBusiness.DTOs.Cliente;
using MasterLoyaltyBusiness.Interfaces;
using MasterLoyaltyData.Interfaces;
using MasterLoyaltyModel.Models;

namespace MasterLoyaltyBusiness.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repo;
    public ClienteService(IClienteRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<ClienteDto>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _repo.GetAllAsync(ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<ClienteDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var c = await _repo.GetByIdAsync(id, ct);
        return c is null ? null : ToDto(c);
    }

    public async Task<ClienteConArticulosDto?> GetWithArticulosAsync(int id, CancellationToken ct = default)
    {
        var c = await _repo.GetWithArticulosAsync(id, ct);
        if (c is null) return null;

        var articulos = c.ClienteArticulos.Select(ca => new ClienteArticuloDto(
            ca.ArticuloId,
            ca.Articulo.Codigo,
            ca.Articulo.Descripcion,
            ca.Cantidad,
            ca.PrecioUnitario,
            ca.Fecha)).ToList();

        return new ClienteConArticulosDto(ToDto(c), articulos);
    }

    public async Task<ClienteDto> CreateAsync(CreateClienteDto dto, CancellationToken ct = default)
    {
        if (await _repo.EmailExistsAsync(dto.Email, null, ct))
            throw new InvalidOperationException($"Ya existe un cliente con email '{dto.Email}'.");

        var rol = string.IsNullOrWhiteSpace(dto.Rol) ? "Cliente" : dto.Rol;
        if (rol != "Cliente" && rol != "Admin")
            throw new InvalidOperationException($"Rol inválido: '{rol}'. Use 'Cliente' o 'Admin'.");

        var entity = new Cliente
        {
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            Direccion = dto.Direccion,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Rol = rol,
            IsActive = true
        };

        await _repo.AddAsync(entity, ct);
        return ToDto(entity);
    }

    public async Task<ClienteDto?> UpdateAsync(int id, UpdateClienteDto dto, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        if (entity is null) return null;

        entity.Nombre = dto.Nombre;
        entity.Apellidos = dto.Apellidos;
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

    private static ClienteDto ToDto(Cliente c) =>
        new(c.ClienteId, c.Nombre, c.Apellidos, c.Direccion, c.Email, c.Rol, c.IsActive);
}