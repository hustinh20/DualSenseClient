using System.Runtime.CompilerServices;

namespace System;

/// <summary>
/// Backports the <see cref="ArgumentException"/> guard helpers added in .NET 7 and 8 to net6.0.
/// </summary>
internal static class ArgumentExceptionPolyfills
{
    extension(ArgumentException)
    {
        /// <summary>
        /// Throws when <paramref name="argument"/> is null or empty.
        /// </summary>
        /// <param name="argument">The argument to validate.</param>
        /// <param name="paramName">Name of the argument, supplied by the compiler.</param>
        public static void ThrowIfNullOrEmpty(string? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            ArgumentNullException.ThrowIfNull(argument, paramName);
            if (argument.Length == 0)
            {
                throw new ArgumentException("The value cannot be an empty string.", paramName);
            }
        }

        /// <summary>
        /// Throws when <paramref name="argument"/> is null, empty, or only white space.
        /// </summary>
        /// <param name="argument">The argument to validate.</param>
        /// <param name="paramName">Name of the argument, supplied by the compiler.</param>
        public static void ThrowIfNullOrWhiteSpace(string? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            ArgumentNullException.ThrowIfNull(argument, paramName);
            if (string.IsNullOrWhiteSpace(argument))
            {
                throw new ArgumentException("The value cannot be an empty string or composed entirely of whitespace.", paramName);
            }
        }
    }
}
