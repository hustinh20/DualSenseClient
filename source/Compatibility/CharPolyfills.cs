namespace System;

/// <summary>
/// Backports the <see cref="char"/> ASCII classification helpers added in .NET 7 to net6.0.
/// </summary>
internal static class CharPolyfills
{
    extension(char)
    {
        /// <summary>
        /// Indicates whether a character is an ASCII hexadecimal digit (0-9, A-F, a-f).
        /// </summary>
        /// <param name="c">The character to test.</param>
        /// <returns>True for an ASCII hexadecimal digit.</returns>
        public static bool IsAsciiHexDigit(char c) => c is >= '0' and <= '9' or >= 'A' and <= 'F' or >= 'a' and <= 'f';
    }
}
