using System.Security.Cryptography;
using System.Text;

namespace FitHub.Application.Modules.Auth.AccountTokens;

public static class AccountToken
{
    public const string PasswordReset = "PasswordReset";
    public const string Invite = "Invite";

    public static string NewRawToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    public static string Hash(string rawToken) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));
}
