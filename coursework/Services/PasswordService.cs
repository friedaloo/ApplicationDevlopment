using System.Security.Cryptography;

namespace coursework.Services;

// Turns a password into a scrambled "hash", so the real password is never stored.
public static class PasswordService
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;

    public static string Hash(string password)
    {
        // The random salt makes two identical passwords produce different hashes.
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = CreateHash(password, salt);

        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public static bool IsCorrect(string password, string savedHash)
    {
        var parts = savedHash.Split(':');
        var salt = Convert.FromBase64String(parts[0]);
        var expectedHash = Convert.FromBase64String(parts[1]);

        return CryptographicOperations.FixedTimeEquals(CreateHash(password, salt), expectedHash);
    }

    private static byte[] CreateHash(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
    }
}
