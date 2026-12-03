using System.Security.Cryptography;
using System.Text;

namespace AndyBox.Host;

public static class Tokens
{
    public static string New()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(24);
        return Convert.ToHexString(randomBytes);
    }

    public static string Hash(string token)
    {
        var tokenBytes = Encoding.UTF8.GetBytes(token);
        var hashBytes = SHA256.HashData(tokenBytes);
        return Convert.ToHexString(hashBytes);
    }

    public static bool Matches(string? token, string? hash)
    {
        if (token == null || hash == null)
        {
            return false;
        }

        var expectedBytes = Encoding.UTF8.GetBytes(Hash(token));
        var actualBytes = Encoding.UTF8.GetBytes(hash);

        return CryptographicOperations.FixedTimeEquals(expectedBytes, actualBytes);
    }
}