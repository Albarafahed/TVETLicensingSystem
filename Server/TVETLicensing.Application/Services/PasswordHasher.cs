using System.Security.Cryptography;
using TVETLicensing.Application.Interfaces.Service;

namespace TVETLicensing.Application.Services;

/// <summary>
/// PBKDF2-SHA256 password hasher.
/// Current format: "v2.{iterations}.{salt}.{key}".
/// Legacy format "{iterations}.{salt}.{key}" is still verified and is reported by NeedsRehash.
/// </summary>
public sealed class PasswordHasher : IPasswordHasher
{
    private const string Version = "v2";
    private const int SaltSize = 16;
    private const int KeySize = 32;
    public const int CurrentIterations = 600_000;

    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password cannot be empty.", nameof(password));

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, CurrentIterations, HashAlgorithmName.SHA256, KeySize);

        return $"{Version}.{CurrentIterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordHash))
            return false;

        if (!TryParse(passwordHash, out var iterations, out var salt, out var expectedKey))
            return false;

        var actualKey = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedKey.Length);
        return CryptographicOperations.FixedTimeEquals(actualKey, expectedKey);
    }

    public bool NeedsRehash(string passwordHash)
    {
        if (!TryParse(passwordHash, out var iterations, out _, out _))
            return true;
        return !passwordHash.StartsWith(Version + ".", StringComparison.Ordinal) || iterations < CurrentIterations;
    }

    private static bool TryParse(string passwordHash, out int iterations, out byte[] salt, out byte[] key)
    {
        iterations = 0;
        salt = [];
        key = [];

        var parts = passwordHash.Split('.');
        string iterText, saltText, keyText;

        if (parts.Length == 4 && parts[0] == Version)
        {
            iterText = parts[1]; saltText = parts[2]; keyText = parts[3];
        }
        else if (parts.Length == 3)
        {
            iterText = parts[0]; saltText = parts[1]; keyText = parts[2];
        }
        else
        {
            return false;
        }

        if (!int.TryParse(iterText, out iterations) || iterations <= 0)
            return false;

        try
        {
            salt = Convert.FromBase64String(saltText);
            key = Convert.FromBase64String(keyText);
        }
        catch (FormatException)
        {
            return false;
        }

        return key.Length > 0;
    }
}
