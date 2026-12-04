namespace TabGen.StringUtils;

/// <summary>
/// Handy extension methods for <see cref="string"/>.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Truncates the string to <paramref name="maxLength"/> characters,
    /// appending "..." when truncation occurs.
    /// </summary>
    public static string Truncate(this string value, int maxLength)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (maxLength < 0) throw new ArgumentOutOfRangeException(nameof(maxLength));

        return value.Length <= maxLength ? value : value[..maxLength] + "...";
    }

    /// <summary>
    /// Returns true if the string is null, empty or whitespace.
    /// </summary>
    public static bool IsBlank(this string? value) => string.IsNullOrWhiteSpace(value);
}