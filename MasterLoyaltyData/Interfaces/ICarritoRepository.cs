using MasterLoyaltyModel.Models;

namespace MasterLoyaltyData.Interfaces;

public interface ICarritoRepository
{
    Task<IReadOnlyList<CarritoItem>> GetCarritoAsync(int clienteId, CancellationToken ct = default);
    Task<CarritoItem?> GetCarritoItemAsync(int clienteId, int articuloId, CancellationToken ct = default);
    Task<CarritoItem> AddCarritoItemAsync(CarritoItem item, CancellationToken ct = default);
    Task UpdateCarritoItemAsync(CarritoItem item, CancellationToken ct = default);
    Task RemoveCarritoItemAsync(CarritoItem item, CancellationToken ct = default);
    Task ClearCarritoAsync(int clienteId, CancellationToken ct = default);
    Task CheckoutAsync(int clienteId, CancellationToken ct = default);

    Task<IReadOnlyList<ClienteArticulo>> GetHistorialAsync(int clienteId, CancellationToken ct = default);
}