using Treeview.Options;
using Xunit;

public class FileSystemSorterTests : IDisposable
{
    private readonly string _root;

    public FileSystemSorterTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "tv-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string MakeFile(string name, int bytes, DateTime? modifiedUtc = null)
    {
        var path = Path.Combine(_root, name);
        File.WriteAllBytes(path, new byte[bytes]);
        if (modifiedUtc is DateTime t)
            File.SetLastWriteTimeUtc(path, t);
        return path;
    }

    private string MakeDir(string name, params (string File, int Bytes)[] files)
    {
        var path = Path.Combine(_root, name);
        Directory.CreateDirectory(path);
        foreach (var (file, bytes) in files)
            File.WriteAllBytes(Path.Combine(path, file), new byte[bytes]);
        return path;
    }

    private static string[] Names(string[] paths) => paths.Select(Path.GetFileName).ToArray()!;

    // ---- Name ----

    [Fact]
    public void Name_Asc_OrdersByName()
    {
        var c = MakeFile("c.txt", 1);
        var a = MakeFile("a.txt", 1);
        var b = MakeFile("b.txt", 1);

        var result = new FileSystemSorter(SortByType.Name, OrderByType.Asc).Sort([c, a, b]);

        Assert.Equal(["a.txt", "b.txt", "c.txt"], Names(result));
    }

    [Fact]
    public void Name_Desc_IsReverseOfAsc()
    {
        var c = MakeFile("c.txt", 1);
        var a = MakeFile("a.txt", 1);
        var b = MakeFile("b.txt", 1);

        var result = new FileSystemSorter(SortByType.Name, OrderByType.Desc).Sort([a, b, c]);

        Assert.Equal(["c.txt", "b.txt", "a.txt"], Names(result));
    }

    // ---- Size ----

    [Fact]
    public void Size_Asc_OrdersBySmallestFirst()
    {
        var big = MakeFile("big", 300);
        var small = MakeFile("small", 10);
        var mid = MakeFile("mid", 50);

        var result = new FileSystemSorter(SortByType.Size, OrderByType.Asc).Sort([big, small, mid]);

        Assert.Equal(["small", "mid", "big"], Names(result));
    }

    [Fact]
    public void Size_Desc_OrdersByLargestFirst()
    {
        var big = MakeFile("big", 300);
        var small = MakeFile("small", 10);
        var mid = MakeFile("mid", 50);

        var result = new FileSystemSorter(SortByType.Size, OrderByType.Desc).Sort([small, mid, big]);

        Assert.Equal(["big", "mid", "small"], Names(result));
    }

    [Fact]
    public void Size_Directory_CountsAsZero_SoSortsBeforeFiles()
    {
        // A directory's contents are not summed, so even a directory holding 1000 bytes
        // sorts as size 0 and comes before a 10-byte file in ascending order.
        var dir = MakeDir("dir", ("inner.bin", 600), ("more.bin", 400));
        var file = MakeFile("file", 10);

        var result = new FileSystemSorter(SortByType.Size, OrderByType.Asc).Sort([file, dir]);

        Assert.Equal(["dir", "file"], Names(result));
    }

    // ---- Modified ----

    [Fact]
    public void Modified_Asc_OldestFirst()
    {
        var newest = MakeFile("newest", 1, new DateTime(2022, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var oldest = MakeFile("oldest", 1, new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var middle = MakeFile("middle", 1, new DateTime(2021, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        var result = new FileSystemSorter(SortByType.Modified, OrderByType.Asc).Sort([newest, oldest, middle]);

        Assert.Equal(["oldest", "middle", "newest"], Names(result));
    }

    [Fact]
    public void Modified_Desc_NewestFirst()
    {
        var newest = MakeFile("newest", 1, new DateTime(2022, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var oldest = MakeFile("oldest", 1, new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var middle = MakeFile("middle", 1, new DateTime(2021, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        var result = new FileSystemSorter(SortByType.Modified, OrderByType.Desc).Sort([oldest, newest, middle]);

        Assert.Equal(["newest", "middle", "oldest"], Names(result));
    }

    // ---- Edge cases ----

    [Fact]
    public void EmptyInput_ReturnsEmpty()
    {
        foreach (var sortBy in Enum.GetValues<SortByType>())
        {
            Assert.Empty(new FileSystemSorter(sortBy, OrderByType.Asc).Sort([]));
            Assert.Empty(new FileSystemSorter(sortBy, OrderByType.Desc).Sort([]));
        }
    }

    [Fact]
    public void SingleItem_ReturnsSameItem()
    {
        var only = MakeFile("only", 5);

        var result = new FileSystemSorter(SortByType.Size, OrderByType.Desc).Sort([only]);

        Assert.Equal([only], result);
    }
}
