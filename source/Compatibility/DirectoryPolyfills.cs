namespace System.IO;

/// <summary>
/// Backports <c>Directory.CreateTempSubdirectory</c>, added in .NET 7, to net6.0.
/// </summary>
internal static class DirectoryPolyfills
{
    extension(Directory)
    {
        /// <summary>
        /// Creates a uniquely named, empty directory in the current user's temporary directory.
        /// </summary>
        /// <param name="prefix">Optional prefix of the directory name.</param>
        /// <returns>The created directory.</returns>
        public static DirectoryInfo CreateTempSubdirectory(string? prefix = null)
        {
            while (true)
            {
                string path = Path.Combine(Path.GetTempPath(), prefix + Path.GetRandomFileName().Replace(".", string.Empty));
                if (!Directory.Exists(path) && !File.Exists(path))
                {
                    return Directory.CreateDirectory(path);
                }
            }
        }
    }
}
