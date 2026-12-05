static class FileSystemHelper
{
    private static readonly EnumerationOptions SizeOptions = new()
    {
        RecurseSubdirectories = true,
        IgnoreInaccessible = true,
        AttributesToSkip = FileAttributes.ReparsePoint,
    };

    public static bool IsFile(string path) => File.Exists(path);

    public static bool IsSymlink(string path) => new FileInfo(path).LinkTarget != null;

    public static long GetSize(string path)
    {
        try
        {
            if (IsSymlink(path))
                return 0;
            if (IsFile(path))
                return new FileInfo(path).Length;
            if (!Directory.Exists(path))
                return 0;
            return new DirectoryInfo(path)
                .EnumerateFiles("*", SizeOptions)
                .Sum(file => file.Length);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return 0;
        }
    }
}
