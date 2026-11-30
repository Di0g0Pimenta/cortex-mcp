using System.Security.Cryptography;
using System.Text;

namespace Cortex.Domain.ValueObjects;

/// <summary>
/// Value Object que identifica de forma determinística uma falha de compilação ou de teste:
/// SHA256 hexadecimal (minúsculas) do código de erro mais a mensagem normalizada. Permite ao
/// <c>VerifyBuildUseCase</c> comparar tentativas consecutivas e emitir <c>LOOP_DETECTED</c>
/// quando o modelo repete exatamente o mesmo erro.
/// </summary>
public sealed record ErrorFingerprint
{
    /// <summary>Comprimento de um hash SHA256 em hexadecimal.</summary>
    public const int HashLength = 64;

    public string Value { get; }

    private ErrorFingerprint(string value) => Value = value;

    /// <summary>
    /// Calcula o fingerprint a partir do código (<c>CS1002</c>, <c>NU1101</c>, ...) e da mensagem crua.
    /// </summary>
    public static ErrorFingerprint Create(string errorCode, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        var normalized = Normalize($"{errorCode.Trim()}|{message.Trim()}");
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));

        return new ErrorFingerprint(Convert.ToHexStringLower(hash));
    }

    /// <summary>Reidrata um fingerprint já calculado (por exemplo vindo do SQLite).</summary>
    public static ErrorFingerprint FromHash(string hash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hash);

        var trimmed = hash.Trim();

        if (trimmed.Length != HashLength || !IsHexadecimal(trimmed))
        {
            throw new ArgumentException(
                "O fingerprint tem de ser um hash SHA256 em hexadecimal com 64 caracteres.",
                nameof(hash));
        }

        return new ErrorFingerprint(trimmed.ToLowerInvariant());
    }

    /// <summary>
    /// Normalização determinística antes do hash: minúsculas invariantes e sequências de espaços
    /// em branco (incluindo quebras de linha) colapsadas num único espaço, sem espaços nas pontas.
    /// </summary>
    public static string Normalize(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var builder = new StringBuilder(text.Length);
        var pendingSpace = false;

        foreach (var character in text.Trim())
        {
            if (char.IsWhiteSpace(character))
            {
                pendingSpace = builder.Length > 0;
                continue;
            }

            if (pendingSpace)
            {
                builder.Append(' ');
                pendingSpace = false;
            }

            builder.Append(char.ToLowerInvariant(character));
        }

        return builder.ToString();
    }

    public override string ToString() => Value;

    private static bool IsHexadecimal(string value)
    {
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
