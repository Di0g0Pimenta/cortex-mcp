using Cortex.Domain.ValueObjects;

namespace Cortex.Domain.Entities;

/// <summary>
/// Entidade que representa uma falha de compilação ou teste já filtrada do log extenso: apenas a
/// linha exata do erro, sem ruído. O <see cref="Fingerprint"/> é calculado no construtor para que
/// nunca exista um diagnóstico sem identidade estável para a deteção de loops.
/// </summary>
public sealed record CompressedDiagnostic
{
    /// <summary>Código do erro (ex.: <c>CS1002</c>, <c>NU1101</c>).</summary>
    public string Code { get; }

    public string Message { get; }

    public string? FilePath { get; }

    public int? Line { get; }

    public int? Column { get; }

    public ErrorFingerprint Fingerprint { get; }

    public CompressedDiagnostic(
        string code,
        string message,
        string? filePath = null,
        int? line = null,
        int? column = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        if (line is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(line), line, "A linha tem de ser um inteiro positivo.");
        }

        if (column is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(column), column, "A coluna tem de ser um inteiro positivo.");
        }

        if (line is null && column is not null)
        {
            throw new ArgumentException("Uma coluna exige uma linha associada.", nameof(column));
        }

        Code = code.Trim();
        Message = message.Trim();
        FilePath = string.IsNullOrWhiteSpace(filePath) ? null : filePath.Trim();
        Line = line;
        Column = column;
        Fingerprint = ErrorFingerprint.Create(Code, Message);
    }
}
