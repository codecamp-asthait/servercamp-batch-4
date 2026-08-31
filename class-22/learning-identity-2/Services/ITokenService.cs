using System.Security.Claims;

namespace learning_identity.Services;

/// <summary>
/// Creates signed JWT tokens for authenticated users.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Builds a signed JWT from the given claims.
    /// </summary>
    /// <param name="claims">The claims to embed in the token.</param>
    /// <returns>A signed JWT string.</returns>
    string CreateToken(List<Claim> claims);
}