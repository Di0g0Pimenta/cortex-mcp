using Cortex.Domain.Entities;

namespace Cortex.UnitTests.Domain;

/// <summary>Testes da entidade <see cref="MicroTask"/> (T1.2).</summary>
public sealed class MicroTaskTests
{
    private static MicroTask CreateTask(
        int order = 1,
        string title = "Definir IRuleRepository",
        string targetFile = "src/Cortex.Domain/IRuleRepository.cs",
        MicroTaskPhase phase = MicroTaskPhase.Contracts,
        string? instructions = "Apenas a interface, sem implementacao.",
        MicroTaskStatus status = MicroTaskStatus.Pending) =>
        new(order, title, targetFile, phase, instructions, status);

    [Fact]
    public void Constructor_ShouldDefaultToPendingAndKeepValues()
    {
        var task = CreateTask();

        Assert.Equal(1, task.Order);
        Assert.Equal("Definir IRuleRepository", task.Title);
        Assert.Equal("src/Cortex.Domain/IRuleRepository.cs", task.TargetFile);
        Assert.Equal(MicroTaskPhase.Contracts, task.Phase);
        Assert.Equal(MicroTaskStatus.Pending, task.Status);
        Assert.Equal("Apenas a interface, sem implementacao.", task.Instructions);
    }

    [Fact]
    public void Constructor_ShouldTrimTextFields()
    {
        var task = CreateTask(title: "  Criar testes  ", targetFile: "  tests/x.cs  ", instructions: "  x  ");

        Assert.Equal("Criar testes", task.Title);
        Assert.Equal("tests/x.cs", task.TargetFile);
        Assert.Equal("x", task.Instructions);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldNormalizeBlankInstructionsToNull(string? instructions)
    {
        var task = CreateTask(instructions: instructions);

        Assert.Null(task.Instructions);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Constructor_ShouldRejectOrderBelowOne(int order)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateTask(order: order));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldRejectBlankTitleAndTargetFile(string? blank)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateTask(title: blank!));
        Assert.ThrowsAny<ArgumentException>(() => CreateTask(targetFile: blank!));
    }

    [Fact]
    public void Constructor_ShouldRejectUndefinedPhaseOrStatus()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateTask(phase: (MicroTaskPhase)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateTask(status: (MicroTaskStatus)99));
    }

    [Fact]
    public void Records_WithSameValues_ShouldBeEqual()
    {
        Assert.Equal(CreateTask(), CreateTask());
        Assert.NotEqual(CreateTask(), CreateTask(status: MicroTaskStatus.Completed));
    }
}
