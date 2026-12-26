namespace MasterLoyaltyBusiness.DTOs.Auth;

public record LoginRequestDto(string Email, string Password);

public record LoginResponseDto
{
    public string Token { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string Nombre { get; init; } = default!;
    public string Rol { get; init; } = default!;
    public int ClienteId { get; init; }
    public DateTime ExpiresAt { get; init; }
}