using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Dukaan.Application.Dtos;
using Dukaan.Application.Features.Auth.Dtos;
using Dukaan.Application.Interfaces;
using Dukaan.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Dukaan.Infrastructure.Data.Services;

public class UserService(
    IUserStore<Merchant> store,
    IOptions<IdentityOptions> optionsAccessor,
    IPasswordHasher<Merchant> passwordHasher,
    IEnumerable<IUserValidator<Merchant>> userValidators,
    IEnumerable<IPasswordValidator<Merchant>> passwordValidators,
    ILookupNormalizer keyNormalizer,
    IdentityErrorDescriber errors,
    IServiceProvider services,
    ILogger<UserManager<Merchant>> logger,
    IConfiguration config)
    : UserManager<Merchant>(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger), IUserService
{
    public async Task<LoginResponseDTO> LoginMerchantAsync(LoginRequestDTO request)
    {
        var user = await FindByEmailAsync(request.Email)
            ?? throw new UnauthorizedAccessException("Invalid credentials");

        var isValid = await CheckPasswordAsync(user, request.Password);
        if (!isValid) throw new UnauthorizedAccessException("Invalid credentials");

        var jwt = GenerateToken(user);
        var expiresAt = DateTime.UtcNow.AddMinutes(
            double.Parse(config["Jwt:ExpireInMinutes"]!));
        return new LoginResponseDTO(jwt, expiresAt);
    }

    public async Task<bool> CreateMerchantAsync(MerchantDto merchant, string password)
    {
        var merchantEo = new Merchant
        {
            UserName = merchant.Email,
            Email = merchant.Email,
            PhoneNumber = merchant.PhoneNumber,
            TenantId = merchant.TenantId,
            RegisteredAt = DateTime.UtcNow,
        };

        var result = await CreateAsync(merchantEo, password);
        return result.Succeeded;
    }

    private string GenerateToken(Merchant user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email!),
            new("tenant_id", user.TenantId.ToString())
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(double.Parse(config["Jwt:ExpireInMinutes"]!)),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)), SecurityAlgorithms.HmacSha256)
        };

        var handler = new JwtSecurityTokenHandler();
        var securityToken = handler.CreateToken(tokenDescriptor);

        return handler.WriteToken(securityToken);
    }
}