using Cortex.Domain.ValueObjects;

namespace Cortex.UnitTests.Domain;

/// <summary>Testes do Value Object <see cref="TokenBudget"/> (T1.2).</summary>
public sealed class TokenBudgetTests
{
    /// <summary>Estimador trivial e monótono: 1 token por caractere.</summary>
    private static int CharCount(string text) => text.Length;

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Constructor_ShouldRejectNonPositiveLimit(int limit)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TokenBudget(limit));
    }

    [Fact]
    public void Default_ShouldBe1200Tokens()
    {
        Assert.Equal(1200, TokenBudget.Default.MaxTokens);
    }

    [Fact]
    public void Budgets_WithSameLimit_ShouldBeEqual()
    {
        Assert.Equal(new TokenBudget(1200), TokenBudget.Default);
        Assert.NotEqual(new TokenBudget(1200), new TokenBudget(800));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(500, true)]
    [InlineData(1200, true)]
    [InlineData(1201, false)]
    public void Fits_ShouldCompareAgainstTheLimit(int estimated, bool expected)
    {
        Assert.Equal(expected, TokenBudget.Default.Fits(estimated));
    }

    [Fact]
    public void Fits_ShouldRejectNegativeEstimate()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TokenBudget.Default.Fits(-1));
    }

    [Theory]
    [InlineData(0, 1200)]
    [InlineData(200, 1000)]
    [InlineData(1200, 0)]
    [InlineData(5000, 0)]
    public void RemainingAfter_ShouldClampToZero(int consumed, int expected)
    {
        Assert.Equal(expected, TokenBudget.Default.RemainingAfter(consumed));
    }

    [Fact]
    public void RemainingAfter_ShouldRejectNegativeConsumption()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TokenBudget.Default.RemainingAfter(-1));
    }

    [Fact]
    public void Truncate_ShouldReturnOriginalContent_WhenItFits()
    {
        var budget = new TokenBudget(10);
        var content = "1234567890";

        var result = budget.Truncate(content, CharCount);

        Assert.Equal(content, result);
    }

    [Fact]
    public void Truncate_ShouldCutToTheLongestPrefixThatFits()
    {
        var budget = new TokenBudget(10);

        var result = budget.Truncate("abcdefghijklmnopqrstuvwxyz", CharCount);

        Assert.Equal("abcdefghij", result);
        Assert.True(budget.Fits(CharCount(result)));
    }

    [Fact]
    public void Truncate_ShouldReturnEmpty_WhenEvenOneCharacterExceedsBudget()
    {
        var budget = new TokenBudget(1);

        var result = budget.Truncate("abc", text => text.Length + 1);

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void Truncate_ShouldNeverSplitSurrogatePair()
    {
        var budget = new TokenBudget(5);
        var content = "\U0001F600\U0001F600\U0001F600"; // 3 emojis = 6 chars UTF-16

        var result = budget.Truncate(content, CharCount);

        Assert.Equal("\U0001F600\U0001F600", result);
        Assert.False(char.IsHighSurrogate(result[^1]));
    }

    [Fact]
    public void Truncate_ShouldWorkWithWordEstimator()
    {
        var budget = new TokenBudget(2);
        var content = "alpha beta gamma delta";
        static int WordCount(string text) =>
            text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

        var result = budget.Truncate(content, WordCount);

        // O maior prefixo que cabe são as duas primeiras palavras (com o separador que as segue).
        Assert.Equal("alpha beta", result.TrimEnd());
        Assert.True(budget.Fits(WordCount(result)));
    }

    [Fact]
    public void Truncate_ShouldRejectNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => TokenBudget.Default.Truncate(null!, CharCount));
        Assert.Throws<ArgumentNullException>(() => TokenBudget.Default.Truncate("x", null!));
    }
}
