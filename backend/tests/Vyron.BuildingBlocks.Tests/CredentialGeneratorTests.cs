using Vyron.BuildingBlocks;

namespace Vyron.BuildingBlocks.Tests;

public sealed class CredentialGeneratorTests
{
    [Fact]
    public void Passwords_have_the_requested_length_and_all_character_classes()
    {
        for (var i = 0; i < 200; i++)
        {
            var p = CredentialGenerator.TemporaryPassword(16);
            Assert.Equal(16, p.Length);
            Assert.Contains(p, char.IsUpper);
            Assert.Contains(p, char.IsLower);
            Assert.Contains(p, char.IsDigit);
            Assert.Contains(p, c => "!#$%".Contains(c));
            Assert.DoesNotContain(p, c => "Il1Oo0".Contains(c));
        }
    }

    [Fact]
    public void Passwords_are_not_repeated() =>
        Assert.Equal(1000, Enumerable.Range(0, 1000).Select(_ => CredentialGenerator.TemporaryPassword()).Distinct().Count());

    [Fact]
    public void Short_passwords_are_refused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CredentialGenerator.TemporaryPassword(8));

    [Fact]
    public void Generated_usernames_are_valid_after_normalization()
    {
        var u = CredentialGenerator.UsernameCandidate();
        Assert.StartsWith("store-", u);
        Assert.Equal(u, CredentialGenerator.NormalizeUsername(u));
    }

    [Theory]
    [InlineData("  Store-ABC123 ", "store-abc123")]
    [InlineData("ＡＢＣ-１２３", "abc-123")]
    public void Usernames_are_normalized(string raw, string expected) =>
        Assert.Equal(expected, CredentialGenerator.NormalizeUsername(raw));

    [Theory]
    [InlineData("ab")]
    [InlineData("-bad")]
    [InlineData("has space")]
    public void Invalid_usernames_are_rejected(string raw) =>
        Assert.Throws<ArgumentException>(() => CredentialGenerator.NormalizeUsername(raw));
}
