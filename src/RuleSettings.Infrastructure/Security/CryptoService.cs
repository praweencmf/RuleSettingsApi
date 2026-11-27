using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace RuleSettings.Infrastructure.Security;

// AES-256-CBC; the key is derived from RULESETTINGS_CRYPTO_KEY, a random IV is prepended to the cipher text.
public sealed class CryptoService : ICryptoService
{
    public const string KeySetting = "RULESETTINGS_CRYPTO_KEY";

    private readonly Lazy<byte[]> _key;

    public CryptoService(IConfiguration configuration)
        : this(configuration[KeySetting]) { }

    public CryptoService(string? secret)
    {
        // Key is only required once something is actually encrypted/decrypted (ENC: values).
        _key = new Lazy<byte[]>(() =>
        {
            if (string.IsNullOrWhiteSpace(secret))
            {
                throw new InvalidOperationException($"{KeySetting} is not configured (required to use an ENC: value; environment variable or user-secrets).");
            }

            return SHA256.HashData(Encoding.UTF8.GetBytes(secret));
        });
    }

    public string Encrypt(string plainText)
    {
        using var aes = Aes.Create();
        aes.Key = _key.Value;
        aes.GenerateIV();
        var cipher = aes.EncryptCbc(Encoding.UTF8.GetBytes(plainText), aes.IV);
        return Convert.ToBase64String(aes.IV.Concat(cipher).ToArray());
    }

    public string Decrypt(string cipherText)
    {
        var key = _key.Value;
        var data = Convert.FromBase64String(cipherText);
        using var aes = Aes.Create();
        aes.Key = key;
        return Encoding.UTF8.GetString(aes.DecryptCbc(data.AsSpan(16), data.AsSpan(0, 16)));
    }
}
