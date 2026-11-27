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
    public void MissingKey_ThrowsOnlyWhenUsed()
    {
        var crypto = new CryptoService((string?)null);

        Assert.Throws<InvalidOperationException>(() => crypto.Encrypt("x"));
    }

    [Fact]
    public void ConnectionString_PlainPasswordWorksWithoutKey()
    {
        var cs = "User Id=U;Password=plain;Data Source=x";

        Assert.Equal(cs, ConnectionStringResolver.Resolve(cs, new CryptoService((string?)null)));
    }

    [Fact]
    public void ConnectionString_EncPasswordWithoutKey_GivesClearError()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            ConnectionStringResolver.Resolve("Password=ENC:abc;", new CryptoService((string?)null)));

        Assert.Contains("RULESETTINGS_CRYPTO_KEY", ex.Message);
    }

    [Fact]
    public void ConnectionString_EncPasswordIsDecrypted()
    {
        var crypto = new CryptoService("dev-key");
        var cs = $"User Id=U;Password=ENC:{crypto.Encrypt("pw1")};Data Source=x";

        Assert.Equal("User Id=U;Password=pw1;Data Source=x", ConnectionStringResolver.Resolve(cs, crypto));
    }
}
