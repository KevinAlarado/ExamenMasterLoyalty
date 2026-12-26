using MasterLoyaltyBusiness.DTOs.Carrito;
using MasterLoyaltyBusiness.Interfaces;
using MasterLoyaltyData.Interfaces;
using MasterLoyaltyModel.Models;

namespace MasterLoyaltyBusiness.Services;

public class CarritoService : ICarritoService
{
    private readonly ICarritoRepository _repo;
    private readonly IArticuloRepository _articuloRepo;

    public CarritoService(ICarritoRepository repo, IArticuloRepository articuloRepo)
    {
        _repo = repo;
        _articuloRepo = articuloRepo;
    }

    public async Task<CarritoDto> GetCarritoAsync(int clienteId, CancellationToken ct = default)
    {
        var items = await _repo.GetCarritoAsync(clienteId, ct);
        return BuildDto(clienteId, items);
    }

    public async Task<CarritoDto> AddItemAsync(int clienteId, AddCarritoItemDto dto, CancellationToken ct = default)
    {
        if (dto.Cantidad <= 0)
            throw new InvalidOperationException("La cantidad debe ser mayor a 0.");

        var articulo = await _articuloRepo.GetByIdAsync(dto.ArticuloId, ct)
            ?? throw new InvalidOperationException($"El artículo {dto.ArticuloId} no existe.");

        var existente = await _repo.GetCarritoItemAsync(clienteId, dto.ArticuloId, ct);

        var nuevaCantidad = (existente?.Cantidad ?? 0) + dto.Cantidad;
        if (articulo.Stock < nuevaCantidad)
            throw new InvalidOperationException($"Stock insuficiente. Disponible: {articulo.Stock}.");

        if (existente is not null)
        {
            existente.Cantidad = nuevaCantidad;
            existente.PrecioUnitario = articulo.Precio;
            await _repo.UpdateCarritoItemAsync(existente, ct);
        }
        else
        {
            await _repo.AddCarritoItemAsync(new CarritoItem
            {
                ClienteId = clienteId,
                ArticuloId = articulo.ArticuloId,
                Cantidad = dto.Cantidad,
                PrecioUnitario = articulo.Precio,
                FechaAgregado = DateTime.UtcNow
            }, ct);
        }

        return await GetCarritoAsync(clienteId, ct);
    }

    public async Task<CarritoDto> UpdateItemAsync(int clienteId, int articuloId, UpdateCarritoItemDto dto, CancellationToken ct = default)
    {
        if (dto.Cantidad <= 0)
            throw new InvalidOperationException("La cantidad debe ser mayor a 0.");

        var existente = await _repo.GetCarritoItemAsync(clienteId, articuloId, ct)
            ?? throw new InvalidOperationException("El artículo no está en el carrito.");

        var articulo = await _articuloRepo.GetByIdAsync(articuloId, ct)
            ?? throw new InvalidOperationException("El artículo no existe.");

        if (articulo.Stock < dto.Cantidad)
            throw new InvalidOperationException($"Stock insuficiente. Disponible: {articulo.Stock}.");

        existente.Cantidad = dto.Cantidad;
        existente.PrecioUnitario = articulo.Precio;
        await _repo.UpdateCarritoItemAsync(existente, ct);

        return await GetCarritoAsync(clienteId, ct);
    }

    public async Task<CarritoDto> RemoveItemAsync(int clienteId, int articuloId, CancellationToken ct = default)
    {
        var existente = await _repo.GetCarritoItemAsync(clienteId, articuloId, ct);
        if (existente is not null)
            await _repo.RemoveCarritoItemAsync(existente, ct);

        return await GetCarritoAsync(clienteId, ct);
    }

    public async Task<CarritoDto> ClearAsync(int clienteId, CancellationToken ct = default)
    {
        await _repo.ClearCarritoAsync(clienteId, ct);
        return await GetCarritoAsync(clienteId, ct);
    }

    public async Task<CompraResultDto> CheckoutAsync(int clienteId, CancellationToken ct = default)
    {
        var antes = await _repo.GetCarritoAsync(clienteId, ct);
        if (antes.Count == 0)
            throw new InvalidOperationException("El carrito está vacío.");

        await _repo.CheckoutAsync(clienteId, ct);

        var items = antes.Select(ca => new CarritoItemDto(
            ca.ArticuloId,
            ca.Articulo.Codigo,
            ca.Articulo.Descripcion,
            ca.Articulo.Imagen,
            ca.PrecioUnitario,
            ca.Cantidad,
            ca.PrecioUnitario * ca.Cantidad,
            DateTime.UtcNow)).ToList();

        return new CompraResultDto(
            clienteId,
            DateTime.UtcNow,
            items,
            items.Sum(i => i.Subtotal),
            items.Sum(i => i.Cantidad));
    }

    public async Task<IReadOnlyList<HistorialCompraDto>> GetHistorialAsync(int clienteId, CancellationToken ct = default)
    {
        var comprados = await _repo.GetHistorialAsync(clienteId, ct);

        return comprados
            .GroupBy(ca => ca.Fecha)
            .OrderByDescending(g => g.Key)
            .Select(g => new HistorialCompraDto(
                g.Key,
                g.Select(ca => new CarritoItemDto(
                    ca.ArticuloId,
                    ca.Articulo.Codigo,
                    ca.Articulo.Descripcion,
                    ca.Articulo.Imagen,
                    ca.PrecioUnitario,
                    ca.Cantidad,
                    ca.PrecioUnitario * ca.Cantidad,
                    ca.Fecha)).ToList(),
                g.Sum(ca => ca.PrecioUnitario * ca.Cantidad),
                g.Sum(ca => ca.Cantidad)))
            .ToList();
    }

    private static CarritoDto BuildDto(int clienteId, IReadOnlyList<CarritoItem> items)
    {
        var dtos = items.Select(c => new CarritoItemDto(
            c.ArticuloId,
            c.Articulo.Codigo,
            c.Articulo.Descripcion,
            c.Articulo.Imagen,
            c.PrecioUnitario,
            c.Cantidad,
            c.PrecioUnitario * c.Cantidad,
            c.FechaAgregado)).ToList();   // carrito activo = siempre false

        return new CarritoDto(
            clienteId,
            dtos,
            dtos.Sum(i => i.Subtotal),
            dtos.Sum(i => i.Cantidad));
    }
}