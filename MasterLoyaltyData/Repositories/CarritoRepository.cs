using MasterLoyaltyData.Interfaces;
using MasterLoyaltyModel.DBContext;
using MasterLoyaltyModel.Models;
using Microsoft.EntityFrameworkCore;

namespace MasterLoyaltyData.Repositories;

public class CarritoRepository : ICarritoRepository
{
    private readonly MasterLoyaltyContext _context;
    private readonly DbSet<CarritoItem> _carrito;
    private readonly DbSet<ClienteArticulo> _historial;

    public CarritoRepository(MasterLoyaltyContext context)
    {
        _context = context;
        _carrito = context.Set<CarritoItem>();
        _historial = context.Set<ClienteArticulo>();
    }

    public async Task<IReadOnlyList<CarritoItem>> GetCarritoAsync(int clienteId, CancellationToken ct = default) =>
        await _carrito.AsNoTracking()
            .Include(c => c.Articulo)
            .Where(c => c.ClienteId == clienteId)
            .OrderBy(c => c.FechaAgregado)
            .ToListAsync(ct);

    public async Task<CarritoItem?> GetCarritoItemAsync(int clienteId, int articuloId, CancellationToken ct = default) =>
        await _carrito.FirstOrDefaultAsync(c => c.ClienteId == clienteId && c.ArticuloId == articuloId, ct);

    public async Task<CarritoItem> AddCarritoItemAsync(CarritoItem item, CancellationToken ct = default)
    {
        await _carrito.AddAsync(item, ct);
        await _context.SaveChangesAsync(ct);
        return item;
    }

    public async Task UpdateCarritoItemAsync(CarritoItem item, CancellationToken ct = default)
    {
        _carrito.Update(item);
        await _context.SaveChangesAsync(ct);
    }

    public async Task RemoveCarritoItemAsync(CarritoItem item, CancellationToken ct = default)
    {
        _carrito.Remove(item);
        await _context.SaveChangesAsync(ct);
    }

    public async Task ClearCarritoAsync(int clienteId, CancellationToken ct = default)
    {
        var items = await _carrito.Where(c => c.ClienteId == clienteId).ToListAsync(ct);
        if (items.Count == 0) return;
        _carrito.RemoveRange(items);
        await _context.SaveChangesAsync(ct);
    }

    public async Task CheckoutAsync(int clienteId, CancellationToken ct = default)
    {
        var items = await _carrito
            .Where(c => c.ClienteId == clienteId)
            .ToListAsync(ct);

        if (items.Count == 0)
            throw new InvalidOperationException("El carrito está vacío.");

        var ahora = DateTime.UtcNow;

        foreach (var item in items)
        {
            var articulo = await _context.Set<Articulo>()
                .FirstOrDefaultAsync(a => a.ArticuloId == item.ArticuloId, ct)
                ?? throw new InvalidOperationException($"El artículo {item.ArticuloId} no existe.");

            if (articulo.Stock < item.Cantidad)
                throw new InvalidOperationException($"Stock insuficiente para '{articulo.Descripcion}'. Disponible: {articulo.Stock}.");

            articulo.Stock -= item.Cantidad;
            articulo.UpdatedAt = ahora;

            // Descontar ArticuloTienda
            var artTiendas = await _context.Set<ArticuloTienda>()
                .Where(at => at.ArticuloId == articulo.ArticuloId)
                .OrderByDescending(at => at.Stock)
                .ToListAsync(ct);

            var restante = item.Cantidad;
            foreach (var at in artTiendas)
            {
                if (restante <= 0) break;
                var descuento = Math.Min(at.Stock, restante);
                at.Stock -= descuento;
                restante -= descuento;
            }

            // Mover a historial
            _historial.Add(new ClienteArticulo
            {
                ClienteId = clienteId,
                ArticuloId = item.ArticuloId,
                Cantidad = item.Cantidad,
                PrecioUnitario = articulo.Precio,
                Fecha = ahora
            });

            // Quitar del carrito
            _carrito.Remove(item);
        }

        await _context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<ClienteArticulo>> GetHistorialAsync(int clienteId, CancellationToken ct = default) =>
        await _historial.AsNoTracking()
            .Include(c => c.Articulo)
            .Where(c => c.ClienteId == clienteId)
            .OrderByDescending(c => c.Fecha)
            .ToListAsync(ct);
}