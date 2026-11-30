using Cortex.Domain.Entities;

namespace Cortex.UnitTests.Domain;

/// <summary>Testes da entidade <see cref="CodeSkeleton"/> (T1.2).</summary>
public sealed class CodeSkeletonTests
{
    private const string ValidHash =
        "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08";

    private static readonly DateTimeOffset UpdatedAt = new(2026, 11, 30, 12, 30, 0, TimeSpan.Zero);

    private static CodeSkeleton CreateSkeleton(
        string filePath = "src/Cortex.Domain/Entities/MicroTask.cs",
        string language = "CSharp",
        string skeletonContent = "public sealed record MicroTask { }",
        string contentHash = ValidHash,
        int estimatedTokens = 10) =>
        new(filePath, language, skeletonContent, contentHash, estimatedTokens, UpdatedAt);

    [Fact]
    public void Constructor_ShouldKeepAllValues()
    {
        var skeleton = CreateSkeleton();

        Assert.Equal("src/Cortex.Domain/Entities/MicroTask.cs", skeleton.FilePath);
        Assert.Equal("CSharp", skeleton.Language);
        Assert.Equal("public sealed record MicroTask { }", skeleton.SkeletonContent);
        Assert.Equal(ValidHash, skeleton.ContentHash);
        Assert.Equal(10, skeleton.EstimatedTokens);
        Assert.Equal(UpdatedAt, skeleton.UpdatedAt);
        Assert.False(skeleton.IsEmpty);
    }

    [Fact]
    public void Constructor_ShouldNormalizeHashToLowerCase()
    {
        var skeleton = CreateSkeleton(contentHash: ValidHash.ToUpperInvariant());

        Assert.Equal(ValidHash, skeleton.ContentHash);
    }

    [Fact]
    public void Constructor_ShouldTrimPathAndLanguage()
    {
        var skeleton = CreateSkeleton(
            filePath: "  scripts/index.ts  ",
            language: "  TypeScript  ");

        Assert.Equal("scripts/index.ts", skeleton.FilePath);
        Assert.Equal("TypeScript", skeleton.Language);
    }

    [Fact]
    public void Constructor_ShouldAllowEmptySkeleton_ForEmptyFile()
    {
        var skeleton = CreateSkeleton(skeletonContent: string.Empty);

        Assert.True(skeleton.IsEmpty);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldRejectBlankFilePath(string? filePath)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateSkeleton(filePath: filePath!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldRejectBlankLanguage(string? language)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateSkeleton(language: language!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("zzzzd081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08")]
    [InlineData("9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a0")]
    public void Constructor_ShouldRejectHashThatIsNotSha256Hex(string contentHash)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateSkeleton(contentHash: contentHash));
    }

    [Fact]
    public void Constructor_ShouldRejectNegativeEstimatedTokens()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateSkeleton(estimatedTokens: -1));
    }

    [Fact]
    public void Records_WithSameValues_ShouldBeEqual()
    {
        Assert.Equal(CreateSkeleton(), CreateSkeleton());
    }
}
