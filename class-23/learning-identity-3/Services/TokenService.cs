using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace learning_identity.Services;

/// <summary>
/// Builds and signs JWT tokens with an HMAC key, issuer and audience.
/// The key/issuer/audience MUST match the values configured in
/// <c>AddJwtBearer</c> in Program.cs, or validation will fail.
/// </summary>
public class TokenService : ITokenService
{
    private static readonly byte[] Key =
        "a-very-long-and-secure-secret-key-at-least-32-chars"u8.ToArray();

    private const string Issuer = "learning-identity-framework";
    private const string Audience = "learning-identity-framework";

    public string CreateToken(List<Claim> claims)
    {
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(30),
            Issuer = Issuer,
            Audience = Audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(tokenDescriptor));
    }
}