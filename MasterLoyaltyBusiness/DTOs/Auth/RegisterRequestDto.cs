
namespace MasterLoyaltyBusiness.DTOs.Auth;

public record RegisterRequestDto(
    string Nombre,
    string Apellidos,
    string? Direccion,
    string Email,
    string Password);