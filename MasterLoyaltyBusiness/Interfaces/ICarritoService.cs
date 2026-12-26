using MasterLoyaltyBusiness.DTOs.Carrito;

public interface ICarritoService
{
    Task<CarritoDto> GetCarritoAsync(int clienteId, CancellationToken ct = default);
    Task<CarritoDto> AddItemAsync(int clienteId, AddCarritoItemDto dto, CancellationToken ct = default);
    Task<CarritoDto> UpdateItemAsync(int clienteId, int articuloId, UpdateCarritoItemDto dto, CancellationToken ct = default);
    Task<CarritoDto> RemoveItemAsync(int clienteId, int articuloId, CancellationToken ct = default);
    Task<CarritoDto> ClearAsync(int clienteId, CancellationToken ct = default);
    Task<CompraResultDto> CheckoutAsync(int clienteId, CancellationToken ct = default);
    Task<IReadOnlyList<HistorialCompraDto>> GetHistorialAsync(int clienteId, CancellationToken ct = default);
}