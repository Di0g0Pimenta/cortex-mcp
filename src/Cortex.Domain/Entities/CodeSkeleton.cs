namespace Cortex.Domain.Entities;

/// <summary>
/// Entidade que representa o esqueleto de assinaturas de um ficheiro do repositório
/// (tabela <c>code_skeletons</c> em SQLite). O <see cref="ContentHash"/> é o SHA256 do conteúdo
/// original e permite reindexar apenas os ficheiros que mudaram.
/// </summary>
public sealed record CodeSkeleton
{
    public const int Sha256HexLength = 64;

    public string FilePath { get; }

    public string Language { get; }

    /// <summary>Apenas assinaturas/contratos, sem corpos de métodos.</summary>
    public string SkeletonContent { get; }

    public string ContentHash { get; }

    public int EstimatedTokens { get; }

    public DateTimeOffset UpdatedAt { get; }

    public CodeSkeleton(
        string filePath,
        string language,
        string skeletonContent,
        string contentHash,
        int estimatedTokens,
        DateTimeOffset updatedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(language);
        ArgumentNullException.ThrowIfNull(skeletonContent);
        ArgumentOutOfRangeException.ThrowIfNegative(estimatedTokens);

        if (!IsSha256Hex(contentHash))
        {
            throw new ArgumentException(
                "O hash de conteúdo tem de ser um SHA256 em hexadecimal com 64 caracteres.",
                nameof(contentHash));
        }

        FilePath = filePath.Trim();
        Language = language.Trim();
        SkeletonContent = skeletonContent;
        ContentHash = contentHash.Trim().ToLowerInvariant();
        EstimatedTokens = estimatedTokens;
        UpdatedAt = updatedAt;
    }

    /// <summary>Indica se o esqueleto não tem qualquer assinatura (ficheiro vazio).</summary>
    public bool IsEmpty => SkeletonContent.Length == 0;

    private static bool IsSha256Hex(string? value)
    {
        if (value is null || value.Length != Sha256HexLength)
        {
            return false;
        }

        foreach (var character in value)
        {
            if (!char.IsAsciiHexDigit(character))
            {
                return false;
            }
        }

        return true;
    }
}
