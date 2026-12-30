namespace Vyron.BuildingBlocks;

/// <summary>Money is always <see cref="decimal"/>; binary floating point is never used for amounts.
/// Rounding policy (PROPOSED D-09): away from zero at document level, 2 decimals for DZD accounting views.</summary>
public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money Dzd(decimal amount) => new(amount, "DZD");

    public static Money operator +(Money a, Money b) { a.EnsureSame(b); return new(a.Amount + b.Amount, a.Currency); }
    public static Money operator -(Money a, Money b) { a.EnsureSame(b); return new(a.Amount - b.Amount, a.Currency); }

    public Money Multiply(decimal factor) => new(Amount * factor, Currency);

    public Money RoundTo(int decimals) =>
        new(Math.Round(Amount, decimals, MidpointRounding.AwayFromZero), Currency);

    /// <summary>Splits a non-negative amount by integer ratios so that the parts always add up to the total
    /// (no cent is lost or created).</summary>
    public IReadOnlyList<Money> Allocate(IReadOnlyList<int> ratios, int decimals = 2)
    {
        if (Amount < 0) throw new ArgumentException("Allocation of negative amounts is not supported.");
        if (ratios.Count == 0 || ratios.Any(r => r < 0) || ratios.Sum() == 0)
            throw new ArgumentException("Ratios must be non-negative and not all zero.", nameof(ratios));

        var unit = 1m;
        for (var i = 0; i < decimals; i++) unit /= 10m;

        var sum = ratios.Sum();
        // Lambdas in a struct cannot read instance members (CS1673), so copy them first.
        var (total, currency) = (Amount, Currency);
        var shares = ratios.Select(r => Math.Round(total * r / sum, decimals, MidpointRounding.ToZero)).ToArray();
        var remainder = Amount - shares.Sum();
        for (var i = 0; i < shares.Length && remainder >= unit; i++)
        {
            if (ratios[i] == 0) continue;
            shares[i] += unit;
            remainder -= unit;
        }
        return shares.Select(a => new Money(a, currency)).ToList();
    }

    private void EnsureSame(Money other)
    {
        if (!string.Equals(Currency, other.Currency, StringComparison.Ordinal))
            throw new InvalidOperationException("Currency mismatch.");
    }
}
