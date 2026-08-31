using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace learning_identity.Services;

/// <summary>
/// Builds and signs JWT tokens using a symmetric (HMAC) signing key.
/// The key lives in code for the demo; in production load it from
/// configuration or a secret store, and keep it at least 32 bytes.
/// </summary>
public class TokenService : ITokenService
{
    private const string Key = "secret-key-secret-key-secret-key-secret-key-secret-key-secret-key";

    public string CreateToken(List<Claim> claims)
    {
        // The SecurityTokenDescriptor describes what goes inside the token:
        // the claims (Subject), when it expires, and how it is signed.
        var tokenDescription = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(30),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)),
                SecurityAlgorithms.HmacSha256Signature)
        };

        // CreateToken builds the token object, WriteToken serializes it to a JWT string.
        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(tokenDescription));
    }
}