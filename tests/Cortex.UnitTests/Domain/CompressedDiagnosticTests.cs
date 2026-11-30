using Cortex.Domain.Entities;

namespace Cortex.UnitTests.Domain;

/// <summary>Testes da entidade <see cref="CompressedDiagnostic"/> (T1.2).</summary>
public sealed class CompressedDiagnosticTests
{
    private static CompressedDiagnostic CreateDiagnostic(
        string code = "CS1002",
        string message = "; expected",
        string? filePath = "src/Cortex.Domain/Entities/MicroTask.cs",
        int? line = 12,
        int? column = 5) =>
        new(code, message, filePath, line, column);

    [Fact]
    public void Constructor_ShouldKeepValuesAndComputeFingerprint()
    {
        var diagnostic = CreateDiagnostic();

        Assert.Equal("CS1002", diagnostic.Code);
        Assert.Equal("; expected", diagnostic.Message);
        Assert.Equal("src/Cortex.Domain/Entities/MicroTask.cs", diagnostic.FilePath);
        Assert.Equal(12, diagnostic.Line);
        Assert.Equal(5, diagnostic.Column);
        Assert.Equal(ErrorFingerprintOf("CS1002", "; expected"), diagnostic.Fingerprint);
    }

    [Fact]
    public void Constructor_ShouldTrimTextFields()
    {
        var diagnostic = CreateDiagnostic(
            code: "  CS1002  ",
            message: "  ; expected  ",
            filePath: "  a.cs  ");

        Assert.Equal("CS1002", diagnostic.Code);
        Assert.Equal("; expected", diagnostic.Message);
        Assert.Equal("a.cs", diagnostic.FilePath);
    }

    [Fact]
    public void Constructor_ShouldDeriveFingerprintFromTrimmedValues()
    {
        var padded = CreateDiagnostic(code: "  CS1002  ", message: "  ; expected  ");
        var clean = CreateDiagnostic();

        Assert.Equal(clean.Fingerprint, padded.Fingerprint);
    }

    [Fact]
    public void Constructor_ShouldAllowMissingLocation()
    {
        var diagnostic = CreateDiagnostic(filePath: null, line: null, column: null);

        Assert.Null(diagnostic.FilePath);
        Assert.Null(diagnostic.Line);
        Assert.Null(diagnostic.Column);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldRejectBlankCodeAndMessage(string? blank)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateDiagnostic(code: blank!));
        Assert.ThrowsAny<ArgumentException>(() => CreateDiagnostic(message: blank!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Constructor_ShouldRejectNonPositiveLine(int line)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateDiagnostic(line: line));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Constructor_ShouldRejectNonPositiveColumn(int column)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateDiagnostic(column: column));
    }

    [Fact]
    public void Constructor_ShouldRejectColumnWithoutLine()
    {
        Assert.Throws<ArgumentException>(() => CreateDiagnostic(line: null, column: 5));
    }

    [Fact]
    public void Diagnostics_WithSameValues_ShouldBeEqual()
    {
        Assert.Equal(CreateDiagnostic(), CreateDiagnostic());
        Assert.NotEqual(CreateDiagnostic(), CreateDiagnostic(line: 13));
    }

    private static Cortex.Domain.ValueObjects.ErrorFingerprint ErrorFingerprintOf(string code, string message) =>
        Cortex.Domain.ValueObjects.ErrorFingerprint.Create(code, message);
}
