using System.Security.Cryptography;
using System.Text;

namespace ThermoSense.Extensions;

public static class PasswordExtension
{
    public static string ToHashPassword(this string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public static bool ToVerifyPassword(this string password, string hashPassword)
    {
        string newHashPassword = password.ToHashPassword();
        return newHashPassword.Equals(hashPassword);
    }
}