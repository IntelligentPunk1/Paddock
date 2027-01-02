using System.Security.Cryptography;

namespace Paddock.Core.Models;

/// <summary>Only gates Paddock UI. Files on disk remain accessible to the Windows user.</summary>
public sealed class GroupCredential
{
    private const int Iterations = 600_000;
    public bool IsPin { get; init; }
    public string Salt { get; init; } = "";
    public string Hash { get; init; } = "";

    public static bool Valid(string secret, bool pin)
        => secret.Length is >= 4 and <= 256 && !string.IsNullOrWhiteSpace(secret)
            && (!pin || secret.All(char.IsAsciiDigit));

    public static GroupCredential Create(string secret, bool pin)
    {
        if (!Valid(secret, pin))
            throw new ArgumentException("Invalid group secret.");

        var salt = RandomNumberGenerator.GetBytes(16);
        return new GroupCredential
        {
            IsPin = pin,
            Salt = Convert.ToBase64String(salt),
            Hash = Convert.ToBase64String(Derive(secret, salt))
        };
    }

    public bool Matches(string secret)
    {
        if (!Valid(secret, IsPin) || Salt is not { Length: 24 } || Hash is not { Length: 44 })
            return false;

        Span<byte> salt = stackalloc byte[16];
        Span<byte> expected = stackalloc byte[32];
        return Convert.TryFromBase64String(Salt, salt, out var n) && n == salt.Length
            && Convert.TryFromBase64String(Hash, expected, out n) && n == expected.Length
            && CryptographicOperations.FixedTimeEquals(expected, Derive(secret, salt));
    }

    private static byte[] Derive(string secret, ReadOnlySpan<byte> salt)
        => Rfc2898DeriveBytes.Pbkdf2(secret, salt, Iterations, HashAlgorithmName.SHA256, 32);
}
