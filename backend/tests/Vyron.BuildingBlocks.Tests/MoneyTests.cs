using Vyron.BuildingBlocks;

namespace Vyron.BuildingBlocks.Tests;

public sealed class MoneyTests
{
    [Fact]
    public void Decimal_arithmetic_is_exact() =>
        Assert.Equal(Money.Dzd(0.3m), Money.Dzd(0.1m) + Money.Dzd(0.2m));

    [Fact]
    public void Adding_different_currencies_throws() =>
        Assert.Throws<InvalidOperationException>(() => Money.Dzd(1m) + new Money(1m, "EUR"));

    [Theory]
    [InlineData("2.345", "2.35")]
    [InlineData("-2.345", "-2.35")]
    [InlineData("2.344", "2.34")]
    public void Rounding_is_away_from_zero(string input, string expected) =>
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture),
            Money.Dzd(decimal.Parse(input, System.Globalization.CultureInfo.InvariantCulture)).RoundTo(2).Amount);

    [Theory]
    [InlineData("100.00")]
    [InlineData("0.01")]
    [InlineData("1234567.89")]
    public void Allocation_never_loses_or_creates_a_cent(string total)
    {
        var amount = decimal.Parse(total, System.Globalization.CultureInfo.InvariantCulture);
        var parts = Money.Dzd(amount).Allocate(new[] { 1, 1, 1 });
        Assert.Equal(amount, parts.Sum(p => p.Amount));
    }

    [Fact]
    public void Allocation_of_one_hundred_in_thirds_gives_the_remainder_to_the_first_share()
    {
        var parts = Money.Dzd(100m).Allocate(new[] { 1, 1, 1 });
        Assert.Equal(new[] { 33.34m, 33.33m, 33.33m }, parts.Select(p => p.Amount).ToArray());
    }

    [Fact]
    public void Invalid_ratios_are_rejected() =>
        Assert.Throws<ArgumentException>(() => Money.Dzd(10m).Allocate(new[] { 0, 0 }));
}
