namespace RuleSettings.Application.Common.Abstractions;

public interface ICryptoService
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
}
