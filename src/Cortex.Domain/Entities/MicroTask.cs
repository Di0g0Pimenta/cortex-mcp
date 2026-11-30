namespace Cortex.Domain.Entities;

/// <summary>Fases do plano de implementação: Contratos → Implementação unitária → Testes.</summary>
public enum MicroTaskPhase
{
    Contracts = 1,
    Implementation = 2,
    Tests = 3,
}

/// <summary>Estado de execução de uma micro-tarefa.</summary>
public enum MicroTaskStatus
{
    Pending = 1,
    InProgress = 2,
    Completed = 3,
}

/// <summary>
/// Entidade que representa um passo atómico de um plano de implementação para modelos pequenos
/// (um ficheiro por passo), devolvido pela ferramenta <c>cortex_plan_steps</c>.
/// </summary>
public sealed record MicroTask
{
    /// <summary>Ordem do passo no plano, a começar em 1.</summary>
    public int Order { get; }

    public string Title { get; }

    /// <summary>Ficheiro único a alterar neste passo.</summary>
    public string TargetFile { get; }

    public MicroTaskPhase Phase { get; }

    public MicroTaskStatus Status { get; }

    /// <summary>Instruções opcionais; texto em branco é normalizado para <c>null</c>.</summary>
    public string? Instructions { get; }

    public MicroTask(
        int order,
        string title,
        string targetFile,
        MicroTaskPhase phase,
        string? instructions = null,
        MicroTaskStatus status = MicroTaskStatus.Pending)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(order, 1);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetFile);

        if (!Enum.IsDefined(phase))
        {
            throw new ArgumentOutOfRangeException(nameof(phase), phase, "Fase de micro-tarefa desconhecida.");
        }

        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status), status, "Estado de micro-tarefa desconhecido.");
        }

        Order = order;
        Title = title.Trim();
        TargetFile = targetFile.Trim();
        Phase = phase;
        Status = status;
        Instructions = string.IsNullOrWhiteSpace(instructions) ? null : instructions.Trim();
    }
}
