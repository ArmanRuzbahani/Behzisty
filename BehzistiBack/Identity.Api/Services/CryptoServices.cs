using System.Security.Cryptography;
using System.Text;

namespace Identity.Api.Services;

public class CryptoService
{
    private const int PasswordIterations = 100_000;
    private const int PasswordHashSize = 32;   // 32 bytes = 256 bit
    private const int PasswordSaltSize = 16;   // 16 bytes salt

    public (byte[] Hash, byte[] Salt) HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password cannot be empty.");

        var salt = RandomNumberGenerator.GetBytes(PasswordSaltSize);

        using var pbkdf2 = new Rfc2898DeriveBytes(
            password,
            salt,
            PasswordIterations,
            HashAlgorithmName.SHA256);

        var hash = pbkdf2.GetBytes(PasswordHashSize);

        return (hash, salt);
    }

    public bool VerifyPassword(string password, byte[] storedHash, byte[] storedSalt)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;

        using var pbkdf2 = new Rfc2898DeriveBytes(
            password,
            storedSalt,
            PasswordIterations,
            HashAlgorithmName.SHA256);

        var computedHash = pbkdf2.GetBytes(PasswordHashSize);

        return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
    }

    public static string Generate6DigitOtp()
    {
        var number = RandomNumberGenerator.GetInt32(100000, 1000000);
        return number.ToString();
    }

    public byte[] HashOtp(string mobile, string code)
    {
        var input = $"{mobile}:{code}";
        using var sha = SHA256.Create();
        return sha.ComputeHash(Encoding.UTF8.GetBytes(input));
    }


    private const int RefreshTokenSize = 32; // bytes

    public static string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(RefreshTokenSize);
        return Convert.ToBase64String(bytes);
    }

    public byte[] HashRefreshToken(string refreshToken)
    {
        using var sha = SHA256.Create();
        return sha.ComputeHash(Encoding.UTF8.GetBytes(refreshToken));
    }
}

