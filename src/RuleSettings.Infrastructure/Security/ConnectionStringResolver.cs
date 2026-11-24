using System.Text.RegularExpressions;
using RuleSettings.Application.Abstractions;

namespace RuleSettings.Infrastructure.Security;

public static class ConnectionStringResolver
{
    public const string Prefix = "ENC:";

    private static readonly Regex PasswordPattern =
        new(@"(?<=Password\s*=\s*)ENC:(?<value>[^;]*)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // Replaces "Password=ENC:<base64>" with the decrypted password; plain passwords are left untouched.
    public static string Resolve(string connectionString, ICryptoService crypto) =>
        PasswordPattern.Replace(connectionString, match => crypto.Decrypt(match.Groups["value"].Value));
}
