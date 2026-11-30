using Cortex.Domain.ValueObjects;

namespace Cortex.UnitTests.Domain;

/// <summary>Testes do Value Object <see cref="ErrorFingerprint"/> (T1.2).</summary>
public sealed class ErrorFingerprintTests
{
    [Fact]
    public void Create_ShouldReturnLowercaseSha256Hex()
    {
        var fingerprint = ErrorFingerprint.Create("CS1002", "; expected");

        Assert.Equal(ErrorFingerprint.HashLength, fingerprint.Value.Length);
        Assert.Equal(fingerprint.Value.ToLowerInvariant(), fingerprint.Value);
        Assert.All(fingerprint.Value, character => Assert.True(char.IsAsciiHexDigit(character)));
    }

    [Fact]
    public void Create_ShouldBeDeterministic()
    {
        var first = ErrorFingerprint.Create("CS1002", "; expected");
        var second = ErrorFingerprint.Create("CS1002", "; expected");

        Assert.Equal(first, second);
        Assert.Equal(first.Value, second.Value);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Create_ShouldIgnoreCasingAndWhitespaceDifferences()
    {
        var first = ErrorFingerprint.Create("CS0103", "The name 'Foo' does not exist");
        var second = ErrorFingerprint.Create("  cs0103 ", "the name   'foo'\n\t does not   exist");

        Assert.Equal(first.Value, second.Value);
    }

    [Fact]
    public void Create_ShouldDiffer_ForDifferentMessages()
    {
        var missingName = ErrorFingerprint.Create("CS0103", "The name 'Foo' does not exist");
        var missingType = ErrorFingerprint.Create("CS0103", "The name 'Bar' does not exist");

        Assert.NotEqual(missingName, missingType);
    }

    [Fact]
    public void Create_ShouldIncludeTheErrorCode()
    {
        var compilerError = ErrorFingerprint.Create("CS1002", "; expected");
        var nugetError = ErrorFingerprint.Create("NU1101", "; expected");

        Assert.NotEqual(compilerError, nugetError);
    }

    [Theory]
    [InlineData(null, "; expected")]
    [InlineData("", "; expected")]
    [InlineData("   ", "; expected")]
    [InlineData("CS1002", null)]
    [InlineData("CS1002", "")]
    [InlineData("CS1002", "   ")]
    public void Create_ShouldRejectBlankInputs(string? code, string? message)
    {
        Assert.ThrowsAny<ArgumentException>(() => ErrorFingerprint.Create(code!, message!));
    }

    [Fact]
    public void FromHash_ShouldNormalizeToLowerCase()
    {
        const string upper = "9F86D081884C7D659A2FEAA0C55AD015A3BF4F1B2B0B822CD15D6C15B0F00A08";

        var fingerprint = ErrorFingerprint.FromHash(upper);

        Assert.Equal(upper.ToLowerInvariant(), fingerprint.Value);
        Assert.Equal(fingerprint.Value, fingerprint.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("zzzzd081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08")]
    [InlineData("9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a088")]
    public void FromHash_ShouldRejectInvalidHashes(string hash)
    {
        Assert.ThrowsAny<ArgumentException>(() => ErrorFingerprint.FromHash(hash));
    }

    [Theory]
    [InlineData("  A   B  ", "a b")]
    [InlineData("line1\n\tline2", "line1 line2")]
    [InlineData("CS1002|; expected", "cs1002|; expected")]
    [InlineData("", "")]
    public void Normalize_ShouldCollapseWhitespaceAndLowercase(string input, string expected)
    {
        Assert.Equal(expected, ErrorFingerprint.Normalize(input));
    }

    [Fact]
    public void Normalize_ShouldRejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => ErrorFingerprint.Normalize(null!));
    }

    [Fact]
    public void Fingerprints_WithSameHash_ShouldBeEqual()
    {
        var hash = ErrorFingerprint.Create("CS1002", "; expected").Value;

        Assert.Equal(ErrorFingerprint.FromHash(hash), ErrorFingerprint.FromHash(hash));
    }
}
