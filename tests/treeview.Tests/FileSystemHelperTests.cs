using Xunit;

public class FileSystemHelperTests : TempDirTestBase
{
    [Fact]
    public void GetSize_File_ReturnsLength()
    {
        var f = MakeFile("f", 123);

        Assert.Equal(123, FileSystemHelper.GetSize(f));
    }

    [Fact]
    public void GetSize_EmptyFile_IsZero()
    {
        var f = MakeFile("empty", 0);

        Assert.Equal(0, FileSystemHelper.GetSize(f));
    }

    [Fact]
    public void GetSize_EmptyDirectory_IsZero()
    {
        var d = MakeDir("empty");

        Assert.Equal(0, FileSystemHelper.GetSize(d));
    }

    [Fact]
    public void GetSize_Directory_IsZero_RegardlessOfContents()
    {
        // Sizing a directory means walking its whole subtree, which is too expensive, so it counts as 0.
        MakeFile("d/a", 100);
        MakeFile("d/sub/b", 200);
        MakeFile("d/sub/deeper/c", 300);

        Assert.Equal(0, FileSystemHelper.GetSize(Path.Combine(Root, "d")));
    }

    [Fact]
    public void GetSize_MissingPath_IsZero_InsteadOfThrowing()
    {
        var missing = Path.Combine(Root, "nope");

        Assert.Equal(0, FileSystemHelper.GetSize(missing));
    }

    [Fact]
    public void GetSize_DanglingSymlink_IsZero_InsteadOfThrowing()
    {
        if (OperatingSystem.IsWindows())
            return;
        var link = Path.Combine(Root, "dangling");
        File.CreateSymbolicLink(link, Path.Combine(Root, "does-not-exist"));

        Assert.Equal(0, FileSystemHelper.GetSize(link));
    }

    [Fact]
    public void GetSize_UnreadableDirectory_IsZero_InsteadOfThrowing()
    {
        if (OperatingSystem.IsWindows())
            return;
        var locked = MakeDir("locked");
        MakeFile("locked/hidden", 999);
        File.SetUnixFileMode(locked, UnixFileMode.None);
        try
        {
            _ = Directory.GetFileSystemEntries(locked);
            return; // running as root: permissions are ignored
        }
        catch (UnauthorizedAccessException) { }

        Assert.Equal(0, FileSystemHelper.GetSize(locked));
    }

    [Fact]
    public void GetSize_DirectoryWithSymlinkLoop_IsZero_AndTerminates()
    {
        if (OperatingSystem.IsWindows())
            return;
        MakeFile("d/file", 100);
        File.CreateSymbolicLink(Path.Combine(Root, "d", "loop"), Path.Combine(Root, "d"));

        var size = RunWithTimeout(() => FileSystemHelper.GetSize(Path.Combine(Root, "d")));

        Assert.Equal(0, size);
    }
}
