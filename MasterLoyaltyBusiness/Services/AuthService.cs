
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MasterLoyaltyBusiness.DTOs.Auth;
using MasterLoyaltyData.Interfaces;
using MasterLoyaltyModel.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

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

    public async Task<LoginResponseDto> RegisterAsync(RegisterRequestDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Apellidos))
            throw new InvalidOperationException("Nombre y apellidos son obligatorios.");

        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new InvalidOperationException("El email es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 6)
            throw new InvalidOperationException("La contraseña debe tener al menos 6 caracteres.");

        if (await _clienteRepo.EmailExistsAsync(dto.Email, null, ct))
            throw new InvalidOperationException($"Ya existe un cliente con email '{dto.Email}'.");

        // Rol fijo: Cliente (el registro público no permite Admin)
        var entity = new Cliente
        {
            Nombre = dto.Nombre.Trim(),
            Apellidos = dto.Apellidos.Trim(),
            Direccion = dto.Direccion?.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Rol = "Cliente",
            IsActive = true
        };

        await _clienteRepo.AddAsync(entity, ct);

        // Reutilizamos la lógica de Login para devolver token
        return await LoginAsync(new LoginRequestDto(entity.Email, dto.Password), ct)
            ?? throw new InvalidOperationException("No se pudo generar el token.");
    }
}