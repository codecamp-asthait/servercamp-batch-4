using System.Security.Claims;

namespace learning_identity.Services;

/// <summary>
/// Demo implementation with a hard-coded user.
/// In a real app this would check a database and verify a password hash.
/// </summary>
public class UserService : IUserService
{
    private const string ValidUsername = "username";
    private const string ValidPassword = "password";

    /// <inheritdoc />
    public bool IsValid(string username, string password)
        => username == ValidUsername && password == ValidPassword;

    /// <summary>
    /// A claim is a key/value statement about the user (e.g. "batch = codecamp-4").
    /// Claims become part of the <see cref="ClaimsIdentity"/> and are stored
    /// in the authentication cookie by <c>SignInAsync</c>.
    /// </summary>
    public List<Claim> GetClaims(string username)
        => new()
        {
            new Claim("username", username),
            new Claim("batch", "codecamp-4")
        };
}