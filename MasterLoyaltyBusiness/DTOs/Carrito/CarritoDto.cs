namespace MasterLoyaltyBusiness.DTOs.Carrito;

public record CarritoItemDto(
    int ArticuloId,
    string Codigo,
    string Descripcion,
    string? Imagen,
    decimal PrecioUnitario,
    int Cantidad,
    decimal Subtotal,
    DateTime Fecha);

public record CarritoDto(
    int ClienteId,
    List<CarritoItemDto> Items,
    decimal Total,
    int TotalUnidades);

public record AddCarritoItemDto(int ArticuloId, int Cantidad);

public record UpdateCarritoItemDto(int Cantidad);

public record CompraResultDto(
    int ClienteId,
    DateTime FechaCompra,
    List<CarritoItemDto> Items,
    decimal Total,
    int TotalUnidades);

public record HistorialCompraDto(
    DateTime FechaCompra,
    List<CarritoItemDto> Items,
    decimal Total,
    int TotalUnidades);