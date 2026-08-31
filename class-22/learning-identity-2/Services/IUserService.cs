using System.Security.Claims;

namespace learning_identity.Services;

/// <summary>
/// Validates user credentials and builds the claims used by both the cookie
/// and JWT login flows. Swap the implementation for a real database later.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Checks whether the given credentials belong to a known user.
    /// </summary>
    bool IsValid(string username, string password);

    /// <summary>
    /// Builds the main claims for an authenticated user
    /// (name, role and how they authenticated).
    /// </summary>
    List<Claim> GetClaims(string username, string authType);

    /// <summary>
    /// Builds a second set of claims (education history) used to show that
    /// a user can hold multiple identities at once.
    /// </summary>
    List<Claim> GetEducationClaims();
}