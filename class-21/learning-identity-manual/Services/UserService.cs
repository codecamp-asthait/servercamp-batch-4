using System.Security.Claims;

namespace learning_identity_manual.Services;

/// <summary>
/// Demo implementation with a hard-coded user.
/// In a real app this would check a database and verify a password hash.
/// </summary>
public class UserService : IUserService
{
    private const string ValidUsername = "shafayet";
    private const string ValidPassword = "password";

    /// <inheritdoc />
    public bool IsValid(string username, string password)
        => username == ValidUsername && password == ValidPassword;

    /// <summary>
    /// A claim is a key/value statement about the user (e.g. "batch = codecamp-4").
    /// In this manual demo the claims are not stored in a cookie by SignInAsync;
    /// the middleware instead builds the identity from the raw cookie it parses.
    /// </summary>
    public List<Claim> GetClaims(string username)
        => new()
        {
            new Claim("username", username),
            new Claim("batch", "codecamp-4")
        };
}