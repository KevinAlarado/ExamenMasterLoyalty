namespace MasterLoyaltyBusiness.DTOs.Cliente;

public record ClienteDto(
    int ClienteId,
    string Nombre,
    string Apellidos,
    string? Direccion,
    string Email,
    string Rol,
    bool IsActive);

public record CreateClienteDto(
    string Nombre,
    string Apellidos,
    string? Direccion,
    string Email,
    string Password,
    string? Rol);

public record UpdateClienteDto(
    string Nombre,
    string Apellidos,
    string? Direccion,
    bool IsActive);

public record ClienteConArticulosDto(
    ClienteDto Cliente,
    List<ClienteArticuloDto> Articulos);

public record ClienteArticuloDto(
    int ArticuloId,
    string Codigo,
    string Descripcion,
    int Cantidad,
    decimal PrecioUnitario,
    DateTime Fecha);