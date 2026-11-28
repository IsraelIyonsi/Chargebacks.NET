using System.Runtime.CompilerServices;

namespace Chargebacks.Internal;

internal static class Guard
{
    public static string RequireCode(string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        RequireText(value, Constants.MaxCodeLength, name);

    public static string RequireTitle(string? value, [CallerArgumentExpression(nameof(value))] string? name = null) =>
        RequireText(value, Constants.MaxTitleLength, name);

    public static T RequireDefined<T>(T value, [CallerArgumentExpression(nameof(value))] string? name = null)
        where T : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new ArgumentOutOfRangeException(name, value, "Undefined enum value.");
        }

        return value;
    }

    private static string RequireText(string? value, int maxLength, string? name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, name);
        if (value.Length > maxLength)
        {
            throw new ArgumentException($"Value must be at most {maxLength} characters.", name);
        }

        foreach (var c in value)
        {
            if (c < Constants.FirstPrintableAscii || c > Constants.LastPrintableAscii)
            {
                throw new ArgumentException("Value must be printable ASCII without control characters.", name);
            }
        }

        return value;
    }
}
