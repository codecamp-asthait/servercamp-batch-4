namespace learning_identity_3_manual;

/// <summary>
/// Shared constants used by both the login endpoints and the middleware.
/// The encryption/signing key MUST be the same everywhere.
/// </summary>
public static class AuthConstants
{
    /// <summary>Name of the encrypted authentication cookie.</summary>
    public const string CookieName = "codecamp";

    /// <summary>DataProtection purpose string used to encrypt/decrypt the cookie.</summary>
    public const string ProtectorPurpose = "codecamp-protector";

    /// <summary>HMAC key used to sign JWTs.</summary>
    public const string SecretKey = "secret-key-secret-key-secret-key-secret-key-secret-key-secret-key";
}