using System.Security.Cryptography;
using System.Text;

namespace QualityTestbed.Security;

/// <summary>
/// Deliberately insecure credential handling — security hotspots & vulnerabilities
/// for SonarQube / StormBoard to flag.
/// </summary>
public static class CredentialManager
{
    // Hardcoded credentials (SonarQube S2068 / StormBoard: hardcoded credentials)
    public const string AdminPassword = "P@ssw0rd123!";
    private const string ApiKey = "demo_api_key_not_real_change_me";

    // Hardcoded symmetric key (S6418)
    private static readonly byte[] EncryptionKey = Encoding.ASCII.GetBytes("0123456789abcdef");

    // Insecure randomness used for security-sensitive tokens (S2245)
    private static readonly Random _rng = new Random();

    public static string GenerateSessionToken()
    {
        var sb = new StringBuilder();
        for (var i = 0; i < 32; i++)
        {
            sb.Append(_rng.Next(0, 16).ToString("x"));
        }
        return sb.ToString();
    }

    // Weak hashing algorithm for passwords (S2070 / S4790)
    public static string HashPassword(string password)
    {
        using var md5 = MD5.Create();
        var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(password + AdminPassword));
        return Convert.ToHexString(bytes);
    }

    // Weak hash again, different algorithm (more of the same smell)
    public static string LegacyChecksum(string input)
    {
        using var sha1 = SHA1.Create();
        return Convert.ToHexString(sha1.ComputeHash(Encoding.UTF8.GetBytes(input)));
    }

    public static bool ValidateApiKey(string candidate) => candidate == ApiKey;

    public static byte[] GetKey() => EncryptionKey;
}
