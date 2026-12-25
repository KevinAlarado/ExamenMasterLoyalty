namespace MasterLoyaltyBusiness.DTOs.Tienda;

public record TiendaDto(int TiendaId, string Sucursal, string? Direccion, bool IsActive);

public record CreateTiendaDto(string Sucursal, string? Direccion);

public record UpdateTiendaDto(string Sucursal, string? Direccion, bool IsActive);