using System.Security.Cryptography;
using System.Text;

namespace WebTimViec.Services;

public static class PasswordService
{
    public const string SecurityStampClaim = "PasswordVersion";

    public static string GetSecurityStamp(string storedPassword)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(storedPassword)));
    }

    public static bool MatchesSecurityStamp(string? stamp, string storedPassword)
    {
        return stamp is { Length: 64 }
            && CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(stamp),
                Encoding.ASCII.GetBytes(GetSecurityStamp(storedPassword)));
    }

    public static string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string storedPassword)
    {
        string[] parts = storedPassword.Split('.', 2);
        if (parts.Length != 2)
        {
            return false;
        }

        try
        {
            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expectedHash = Convert.FromBase64String(parts[1]);
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
