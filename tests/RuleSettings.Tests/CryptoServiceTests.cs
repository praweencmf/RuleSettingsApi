namespace RuleSettings.Tests;

public class CryptoServiceTests
{
    [Fact]
    public void EncryptThenDecrypt_ReturnsOriginal()
    {
        var crypto = new CryptoService("dev-key");
        var cipher = crypto.Encrypt("S3cret!");

        Assert.NotEqual("S3cret!", cipher);
        Assert.Equal("S3cret!", crypto.Decrypt(cipher));
    }

    [Fact]
    public void Decrypt_WithWrongKey_Throws()
    {
        var cipher = new CryptoService("key-a").Encrypt("S3cret!");

        Assert.ThrowsAny<Exception>(() => new CryptoService("key-b").Decrypt(cipher));
    }

    [Fact]
    public void MissingKey_Throws() => Assert.Throws<InvalidOperationException>(() => new CryptoService((string?)null));

    [Fact]
    public void ConnectionString_EncPasswordIsDecrypted()
    {
        var crypto = new CryptoService("dev-key");
        var cs = $"User Id=U;Password=ENC:{crypto.Encrypt("pw1")};Data Source=x";

        Assert.Equal("User Id=U;Password=pw1;Data Source=x", ConnectionStringResolver.Resolve(cs, crypto));
    }
}
