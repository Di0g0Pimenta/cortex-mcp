namespace Cortex.Domain.ValueObjects;

/// <summary>
/// Value Object que representa o teto rígido de tokens injetáveis no contexto de um modelo local
/// (ver <c>docs/02-ARCHITECTURE.md</c>). Garante o invariante de que o limite é sempre positivo e
/// oferece truncagem segura de texto sem depender de nenhum contador concreto: o estimador de tokens
/// é injetado como delegate, mantendo o <c>Cortex.Domain</c> livre de dependências externas.
/// </summary>
public sealed record TokenBudget
{
    /// <summary>Teto padrão documentado na arquitetura: 1200 tokens.</summary>
    public const int DefaultMaxTokens = 1200;

    public int MaxTokens { get; }

    public TokenBudget(int maxTokens)
    {
        if (maxTokens <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxTokens),
                maxTokens,
                "O orçamento de tokens tem de ser maior que zero.");
        }

        MaxTokens = maxTokens;
    }

    /// <summary>Orçamento padrão de 1200 tokens.</summary>
    public static TokenBudget Default => new(DefaultMaxTokens);

    /// <summary>Indica se um bloco com <paramref name="estimatedTokens"/> tokens cabe inteiro no orçamento.</summary>
    public bool Fits(int estimatedTokens)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(estimatedTokens);

        return estimatedTokens <= MaxTokens;
    }

    /// <summary>
    /// Tokens que sobram depois de consumir <paramref name="consumedTokens"/>. Nunca devolve valores
    /// negativos (o excesso é aplanado em zero) para que o chamador possa decidir o que cortar.
    /// </summary>
    public int RemainingAfter(int consumedTokens)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(consumedTokens);

        return Math.Max(0, MaxTokens - consumedTokens);
    }

    /// <summary>
    /// Truncagem segura: devolve o maior prefixo de <paramref name="content"/> cujo custo estimado
    /// não excede <see cref="MaxTokens"/>. Devolve o próprio <paramref name="content"/> quando já cabe.
    /// O estimador deve ser monótono (mais caracteres nunca custa menos tokens), pois a pesquisa é binária.
    /// </summary>
    public string Truncate(string content, Func<string, int> estimateTokens)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(estimateTokens);

        if (Fits(estimateTokens(content)))
        {
            return content;
        }

        var low = 0;
        var high = content.Length;

        while (low < high)
        {
            var middle = low + ((high - low + 1) / 2);

            if (Fits(estimateTokens(content[..middle])))
            {
                low = middle;
            }
            else
            {
                high = middle - 1;
            }
        }

        // Nunca corta a meio de um par surrogate (emoji, caracteres fora do BMP):
        // remover o high surrogate só pode reduzir o custo, logo o resultado continua a caber.
        if (low > 0 && low < content.Length
            && char.IsHighSurrogate(content[low - 1])
            && char.IsLowSurrogate(content[low]))
        {
            low--;
        }

        return content[..low];
    }
}
