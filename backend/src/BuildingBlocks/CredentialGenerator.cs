using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Vyron.BuildingBlocks;

/// <summary>Generates and normalizes login names and one-time temporary passwords.
/// Uses the operating-system CSPRNG with unbiased sampling; nothing here is ever logged or stored in plaintext.</summary>
public static partial class CredentialGenerator
{
    private const string Upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Lower = "abcdefghijkmnopqrstuvwxyz";
    private const string Digits = "23456789";
    private const string Symbols = "!#$%";
    private const string Alphabet = Upper + Lower + Digits + Symbols;      // no look-alike characters
    private const string UsernameAlphabet = "abcdefghjkmnpqrstuvwxyz23456789";

    [GeneratedRegex("^[a-z0-9][a-z0-9._-]{2,63}$")]
    private static partial Regex UsernamePattern();

    public static string TemporaryPassword(int length = 16)
    {
        if (length < 12) throw new ArgumentOutOfRangeException(nameof(length), "Temporary passwords must be at least 12 characters.");
        while (true)
        {
            var sb = new StringBuilder(length);
            for (var i = 0; i < length; i++) sb.Append(Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)]);
            var p = sb.ToString();
            if (p.Any(c => Upper.Contains(c)) && p.Any(c => Lower.Contains(c)) && p.Any(c => Digits.Contains(c)) && p.Any(c => Symbols.Contains(c)))
                return p;
        }
    }

    /// <summary>A candidate login name; uniqueness is decided by the database constraint, not here.</summary>
    public static string UsernameCandidate()
    {
        var sb = new StringBuilder("store-");
        for (var i = 0; i < 8; i++) sb.Append(UsernameAlphabet[RandomNumberGenerator.GetInt32(UsernameAlphabet.Length)]);
        return sb.ToString();
    }

    /// <summary>Trim, Unicode NFKC, lower-case invariant; throws when the result is not an allowed login name.</summary>
    public static string NormalizeUsername(string raw)
    {
        var n = raw.Trim().Normalize(NormalizationForm.FormKC).ToLowerInvariant();
        if (!UsernamePattern().IsMatch(n)) throw new ArgumentException("Invalid username.", nameof(raw));
        return n;
    }
}
