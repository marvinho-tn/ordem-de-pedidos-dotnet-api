namespace Lib.Shared;

using System.Text.RegularExpressions;

public static partial class PasswordUtils
{
    public static bool IsValidPassword(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            return false;

        var hasUpper = HasUpperRegex().IsMatch(password);
        var hasLower = HasLowerRegex().IsMatch(password);
        var hasDigit = HasDigitRegex().IsMatch(password);
        var hasSpecial = HasSpecialRegex().IsMatch(password);

        return hasUpper && hasLower && hasDigit && hasSpecial;
    }
    
    public static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
    
    public static bool CheckPassword(string password, string hashed)
    {
        return BCrypt.Net.BCrypt.Verify(password, hashed);
    }

    [GeneratedRegex("[A-Z]")]
    private static partial Regex HasUpperRegex();
    [GeneratedRegex("[a-z]")]
    private static partial Regex HasLowerRegex();
    [GeneratedRegex(@"\d")]
    private static partial Regex HasDigitRegex();
    [GeneratedRegex(@"[!@#$%^&*(),.?""{}|<>]")]
    private static partial Regex HasSpecialRegex();
}