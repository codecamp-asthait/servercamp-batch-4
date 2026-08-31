namespace learning_identity_3_manual.Middleware;

/// <summary>
/// Endpoint metadata that declares which authentication schemes a route accepts.
/// Attached to an endpoint with <c>.WithMetadata(new AuthMetadata("Cookies"))</c>.
/// This plays the role that <c>AuthorizeAttribute.AuthenticationSchemes</c> plays
/// in the framework version.
/// </summary>
public class AuthMetadata
{
    /// <summary>The scheme names a route accepts (e.g. "Cookies", "Bearer").</summary>
    public string[] Schemes { get; }

    public AuthMetadata(params string[] schemes)
    {
        Schemes = schemes;
    }
}