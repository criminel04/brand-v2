using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Vyron.BuildingBlocks;

public sealed record AuditEntry(long Index, string AtUtc, string Actor, string Action, string Target, string Result);

/// <summary>Tamper-evident audit chain: each hash covers the previous hash and the canonical entry.
/// The canonical form and separators are shared with scripts/audit_chain_reference.py and the design preview.</summary>
public static class AuditChain
{
    private const char FieldSeparator = '\u001f';
    private const char RecordSeparator = '\u001e';

    public static string Canonical(AuditEntry e) =>
        string.Join(FieldSeparator, e.Index.ToString(CultureInfo.InvariantCulture), e.AtUtc, e.Actor, e.Action, e.Target, e.Result);

    public static string Next(string previousHash, AuditEntry e)
    {
        var bytes = Encoding.UTF8.GetBytes(previousHash + RecordSeparator + Canonical(e));
        return Convert.ToHexStringLower(SHA256.HashData(bytes));
    }

    public static IReadOnlyList<string> Build(IReadOnlyList<AuditEntry> entries)
    {
        var hashes = new List<string>(entries.Count);
        var previous = string.Empty;
        foreach (var e in entries)
        {
            previous = Next(previous, e);
            hashes.Add(previous);
        }
        return hashes;
    }

    /// <summary>Index of the first entry whose stored hash no longer matches, or -1 when the chain is intact.
    /// A missing or extra entry is reported at the position where the lists diverge.</summary>
    public static int FirstBroken(IReadOnlyList<AuditEntry> entries, IReadOnlyList<string> storedHashes)
    {
        var current = Build(entries);
        var n = Math.Min(current.Count, storedHashes.Count);
        for (var i = 0; i < n; i++)
            if (!string.Equals(current[i], storedHashes[i], StringComparison.Ordinal)) return i;
        return current.Count == storedHashes.Count ? -1 : n;
    }
}
