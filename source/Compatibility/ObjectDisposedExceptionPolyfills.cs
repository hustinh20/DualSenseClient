namespace System;

/// <summary>
/// Backports the <see cref="ObjectDisposedException"/> guard helpers added in .NET 7 to net6.0.
/// </summary>
internal static class ObjectDisposedExceptionPolyfills
{
    extension(ObjectDisposedException)
    {
        /// <summary>
        /// Throws when <paramref name="condition"/> is true.
        /// </summary>
        /// <param name="condition">Whether the instance is disposed.</param>
        /// <param name="instance">The disposed instance, whose type names the exception.</param>
        public static void ThrowIf(bool condition, object instance)
        {
            if (condition)
            {
                throw new ObjectDisposedException(instance?.GetType().FullName);
            }
        }

        /// <summary>
        /// Throws when <paramref name="condition"/> is true.
        /// </summary>
        /// <param name="condition">Whether the instance is disposed.</param>
        /// <param name="type">Type of the disposed instance.</param>
        public static void ThrowIf(bool condition, Type type)
        {
            if (condition)
            {
                throw new ObjectDisposedException(type?.FullName);
            }
        }
    }
}
