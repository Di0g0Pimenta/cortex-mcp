namespace Cortex.Domain.Entities;

/// <summary>
/// Entidade que representa uma regra de arquitetura ou convenção guardada na memória técnica
/// (tabela <c>architecture_rules</c> em SQLite). Prioridade 1 = crítica (injetada sempre),
/// 3 = apenas sob demanda.
/// </summary>
public sealed record ArchitectureRule
{
    public const int MinPriority = 1;
    public const int MaxPriority = 3;

    public Guid Id { get; }

    public string Category { get; }

    public string Title { get; }

    public string Content { get; }

    /// <summary>Prioridade entre 1 (crítica) e 3 (sob demanda).</summary>
    public int Priority { get; }

    public int EstimatedTokens { get; }

    public DateTimeOffset CreatedAt { get; }

    public bool IsActive { get; }

    public ArchitectureRule(
        Guid id,
        string category,
        string title,
        string content,
        int priority,
        int estimatedTokens,
        DateTimeOffset createdAt,
        bool isActive = true)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("A regra precisa de um identificador válido.", nameof(id));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        if (priority is < MinPriority or > MaxPriority)
        {
            throw new ArgumentOutOfRangeException(
                nameof(priority),
                priority,
                $"A prioridade tem de estar entre {MinPriority} e {MaxPriority}.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(estimatedTokens);

        Id = id;
        Category = category.Trim();
        Title = title.Trim();
        Content = content.Trim();
        Priority = priority;
        EstimatedTokens = estimatedTokens;
        CreatedAt = createdAt;
        IsActive = isActive;
    }

    /// <summary>Indica se a regra deve ser injetada em todos os contextos.</summary>
    public bool IsCritical => IsActive && Priority == MinPriority;
}
