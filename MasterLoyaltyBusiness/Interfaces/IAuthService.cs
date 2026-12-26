
using MasterLoyaltyBusiness.DTOs.Auth;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto, CancellationToken ct = default);
}