using System.Security.Claims;

namespace learning_identity_manual.Services;

/// <summary>
/// Validates user credentials and builds the claims that represent a logged-in user.
/// The implementation can be swapped later (e.g. for a real database).
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Checks whether the given credentials belong to a known user.
    /// </summary>
    /// <param name="username">The username to check.</param>
    /// <param name="password">The password to check.</param>
    /// <returns><c>true</c> if the credentials are valid; otherwise <c>false</c>.</returns>
    bool IsValid(string username, string password);

    /// <summary>
    /// Builds the list of claims for an authenticated user.
    /// </summary>
    /// <param name="username">The authenticated username.</param>
    /// <returns>The claims attached to the user's identity.</returns>
    List<Claim> GetClaims(string username);
}