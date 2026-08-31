namespace learning_identity.Services;

/// <summary>
/// Derives the organization and role claims from the user's email address.
/// Swap this for real organization/role tables stored in the database later.
/// </summary>
public interface IUserService
{
    /// <summary>Maps an email domain to an organization name.</summary>
    string GetOrganization(string email);

    /// <summary>Maps an email to a role (admin or user).</summary>
    string GetRole(string email);
}