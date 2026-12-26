
using MasterLoyaltyBusiness.DTOs.Auth;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto, CancellationToken ct = default);
    Task<LoginResponseDto> RegisterAsync(RegisterRequestDto dto, CancellationToken ct = default);
}