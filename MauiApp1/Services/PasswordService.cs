using System.Security.Cryptography;
using System.Text;

namespace MauiApp1.Services;

public class PasswordOptions
{
    public int Length { get; set; } = 16;
    public bool IncludeUppercase { get; set; } = true;
    public bool IncludeLowercase { get; set; } = true;
    public bool IncludeDigits { get; set; } = true;
    public bool IncludeSymbols { get; set; } = true;
    public bool ExcludeAmbiguous { get; set; } = false;
}

public enum PasswordStrength
{
    VeryWeak = 0,
    Weak = 1,
    Medium = 2,
    Strong = 3,
    VeryStrong = 4
}
public static class PasswordService
{
    private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
    private const string Digits = "0123456789";
    private const string Symbols = "!@#$%^&*()-_=+[]{}<>?/|~";
    private const string Ambiguous = "Il1O0o";

    public static string Generate(PasswordOptions options)
    {
        var pool = new StringBuilder();
        var required = new List<char>();

        if (options.IncludeUppercase)
        {
            var set = Filter(Uppercase, options.ExcludeAmbiguous);
            pool.Append(set);
            if (set.Length > 0) required.Add(PickRandom(set));
        }
        if (options.IncludeLowercase)
        {
            var set = Filter(Lowercase, options.ExcludeAmbiguous);
            pool.Append(set);
            if (set.Length > 0) required.Add(PickRandom(set));
        }
        if (options.IncludeDigits)
        {
            var set = Filter(Digits, options.ExcludeAmbiguous);
            pool.Append(set);
            if (set.Length > 0) required.Add(PickRandom(set));
        }
        if (options.IncludeSymbols)
        {
            pool.Append(Symbols);
            required.Add(PickRandom(Symbols));
        }

        var charPool = pool.ToString();
        if (string.IsNullOrEmpty(charPool) || options.Length < 1)
            return string.Empty;

        var result = new char[options.Length];
        for (int i = 0; i < options.Length; i++)

            result[i] = charPool[RandomNumberGenerator.GetInt32(charPool.Length)];

        var positions = new HashSet<int>();
        foreach (var c in required)
        {
            if (positions.Count >= options.Length) break;
            int pos;

            do { pos = RandomNumberGenerator.GetInt32(options.Length); }
            while (positions.Contains(pos));

            positions.Add(pos);
            result[pos] = c;
        }

        return new string(result);

    }

    private static string Filter(string source, bool excludeAmbiguous)
    {

        if (!excludeAmbiguous) return source;
        var sb = new StringBuilder();
        foreach (var c in source)
            if (!Ambiguous.Contains(c)) sb.Append(c);
        return sb.ToString();

    }

    private static char PickRandom(string s) =>

        s[RandomNumberGenerator.GetInt32(s.Length)];

    public static PasswordStrength CalculateStrength(string password)
    {
        if (string.IsNullOrEmpty(password)) return PasswordStrength.VeryWeak;

        int score = 0;
        if (password.Length >= 8) score++;
        if (password.Length >= 12) score++;
        if (password.Length >= 16) score++;
        if (password.Length >= 24) score++;

        bool hasUpper = false, hasLower = false, hasDigit = false, hasSymbol = false;
        foreach (var c in password)

        {
            if (char.IsUpper(c)) hasUpper = true;
            else if (char.IsLower(c)) hasLower = true;
            else if (char.IsDigit(c)) hasDigit = true;
            else hasSymbol = true;
        }

        if (hasUpper && hasLower) score++;
        if (hasDigit) score++;
        if (hasSymbol) score++;
        return score switch
        {
            <= 2 => PasswordStrength.VeryWeak,
            3 => PasswordStrength.Weak,
            4 or 5 => PasswordStrength.Medium,
            6 => PasswordStrength.Strong,
            _ => PasswordStrength.VeryStrong
        };
    }
}
