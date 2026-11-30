using Cortex.Domain.Entities;

namespace Cortex.UnitTests.Domain;

/// <summary>Testes da entidade <see cref="ArchitectureRule"/> (T1.2).</summary>
public sealed class ArchitectureRuleTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 11, 30, 10, 0, 0, TimeSpan.Zero);

    private static ArchitectureRule CreateRule(
        Guid? id = null,
        string category = "Arquitetura",
        string title = "Clean Architecture",
        string content = "Domain nao referencia outras camadas.",
        int priority = 1,
        int estimatedTokens = 12,
        bool isActive = true) =>
        new(id ?? Guid.NewGuid(), category, title, content, priority, estimatedTokens, CreatedAt, isActive);

    [Fact]
    public void Constructor_ShouldKeepAllValues_AndDefaultToActive()
    {
        var id = Guid.NewGuid();

        var rule = CreateRule(id: id);

        Assert.Equal(id, rule.Id);
        Assert.Equal("Arquitetura", rule.Category);
        Assert.Equal("Clean Architecture", rule.Title);
        Assert.Equal(1, rule.Priority);
        Assert.Equal(12, rule.EstimatedTokens);
        Assert.Equal(CreatedAt, rule.CreatedAt);
        Assert.True(rule.IsActive);
        Assert.True(rule.IsCritical);
    }

    [Fact]
    public void Constructor_ShouldTrimTextFields()
    {
        var rule = CreateRule(category: "  BaseDeDados  ", title: "  SQLite  ", content: "  usar WAL  ");

        Assert.Equal("BaseDeDados", rule.Category);
        Assert.Equal("SQLite", rule.Title);
        Assert.Equal("usar WAL", rule.Content);
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyGuid()
    {
        Assert.Throws<ArgumentException>(() => CreateRule(id: Guid.Empty));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldRejectBlankTextFields(string? blank)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateRule(category: blank!));
        Assert.ThrowsAny<ArgumentException>(() => CreateRule(title: blank!));
        Assert.ThrowsAny<ArgumentException>(() => CreateRule(content: blank!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4)]
    public void Constructor_ShouldRejectPriorityOutsideOneToThree(int priority)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateRule(priority: priority));
    }

    [Fact]
    public void Constructor_ShouldRejectNegativeEstimatedTokens()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateRule(estimatedTokens: -1));
    }

    [Fact]
    public void InactiveRule_ShouldNotBeCritical()
    {
        var rule = CreateRule(priority: 1, isActive: false);

        Assert.False(rule.IsActive);
        Assert.False(rule.IsCritical);
    }

    [Fact]
    public void OnDemandRule_ShouldNotBeCritical()
    {
        var rule = CreateRule(priority: 3);

        Assert.False(rule.IsCritical);
    }

    [Fact]
    public void Records_WithSameValues_ShouldBeEqual()
    {
        var id = Guid.NewGuid();

        var first = CreateRule(id: id);
        var second = CreateRule(id: id);

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }
}
