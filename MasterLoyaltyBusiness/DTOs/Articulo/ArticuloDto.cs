namespace MasterLoyaltyBusiness.DTOs.Articulo;

public record ArticuloDto(
    int ArticuloId,
    string Codigo,
    string Descripcion,
    decimal Precio,
    string? Imagen,
    int Stock,
    bool IsActive);

public record ArticuloTiendaInputDto(int TiendaId, int Stock, decimal? Precio);

public record CreateArticuloDto(
    string Codigo,
    string Descripcion,
    decimal Precio,
    string? Imagen,
    int Stock,
    List<ArticuloTiendaInputDto>? Tiendas);

public record UpdateArticuloDto(
    string Codigo,
    string Descripcion,
    decimal Precio,
    string? Imagen,
    int Stock,
    bool IsActive,
    List<ArticuloTiendaInputDto>? Tiendas);

public record ArticuloConTiendasDto(
    ArticuloDto Articulo,
    List<ArticuloTiendaDto> Tiendas);

public record ArticuloTiendaDto(
    int TiendaId,
    string Sucursal,
    string? Direccion,
    int Stock,
    decimal? Precio,
    DateTime Fecha);