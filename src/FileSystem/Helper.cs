static class FileSystemHelper
{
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
            return 0;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return 0;
        }
    }
}
