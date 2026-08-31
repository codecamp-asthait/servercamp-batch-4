using System.Security.Claims;

namespace learning_identity.Services;

/// <summary>
/// Demo implementation with a hard-coded user.
/// In a real app this would check a database and verify a password hash.
/// </summary>
public class UserService : IUserService
{
    private const string ValidUsername = "codecamp";
    private const string ValidPassword = "password";

    /// <inheritdoc />
    public bool IsValid(string username, string password)
        => username == ValidUsername && password == ValidPassword;

    /// <summary>
    /// The "identity card" claims: name, role, and which scheme authenticated the user.
    /// These are written into the cookie by SignInAsync and into the JWT claims.
    /// </summary>
    public List<Claim> GetClaims(string username, string authType)
        => new()
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, "admin"),
            new Claim("auth_type", authType)
        };

    /// <summary>
    /// A second, independent set of claims ("education history").
    /// Demonstrates that a <see cref="ClaimsPrincipal"/> can carry several
    /// <see cref="ClaimsIdentity"/> objects — like a national ID plus a passport.
    /// </summary>
    public List<Claim> GetEducationClaims()
        => new()
        {
            new Claim("ssc", "true"),
            new Claim("hsc", "true"),
            new Claim("bsc", "true")
        };
}