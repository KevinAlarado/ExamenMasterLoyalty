
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MasterLoyaltyData.Interfaces;
using MasterLoyaltyBusiness.DTOs.Auth;
using Microsoft.Extensions.Configuration;

public class AuthService : IAuthService
{
    private readonly IClienteRepository _clienteRepo;
    private readonly IConfiguration _config;

    public AuthService(IClienteRepository clienteRepo, IConfiguration config)
    {
        _clienteRepo = clienteRepo;
        _config = config;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto, CancellationToken ct = default)
    {
        var cliente = await _clienteRepo.GetByEmailAsync(dto.Email, ct);
        if (cliente is null) return null;

        // Verificar contraseña con BCrypt
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, cliente.PasswordHash))
            return null;

        // Generar JWT
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, cliente.ClienteId.ToString()),
            new(ClaimTypes.Email, cliente.Email),
            new(ClaimTypes.Name, $"{cliente.Nombre} {cliente.Apellidos}"),
            new(ClaimTypes.Role, cliente.Rol)  // "Cliente" o "Admin"
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiresMinutes"]!)),
            signingCredentials: creds
        );

        return new LoginResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Email = cliente.Email,
            Nombre = cliente.Nombre,
            Rol = cliente.Rol,
            ClienteId = cliente.ClienteId,
            ExpiresAt = token.ValidTo
        };
    }
}