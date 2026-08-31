namespace learning_identity.Services;

/// <summary>
/// Demo claim derivation based purely on the email address.
/// Example: shafayet@ait.com -> organization "ait", role "admin".
/// </summary>
public class UserService : IUserService
{
    public string GetOrganization(string email)
        => email switch
        {
            var e when e.EndsWith("@ait.com") => "ait",
            var e when e.EndsWith("@optimizely.com") => "optimizely",
            var e when e.EndsWith("@fieldnation.com") => "fieldnation",
            _ => "unknown"
        };

    public string GetRole(string email)
        => email.StartsWith("shafayet@") ? "admin" : "user";
}