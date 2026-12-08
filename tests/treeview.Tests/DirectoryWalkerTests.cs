using Treeview.Options;
using Xunit;

public class DirectoryWalkerTests : TempDirTestBase
{
    private static string[] ChildNames(IEnumerable<Treeview.Models.Node> tree) =>
        tree.Skip(1).Select(n => n.Name).ToArray();

    private List<Treeview.Models.Node> Walk(
        int maxDepth = 0,
        SortByType sortBy = SortByType.Name,
        OrderByType orderBy = OrderByType.Asc,
        string? path = null
    ) => new DirectoryWalker(
        path ?? Root,
        maxDepth,
        new FileSystemSorter(sortBy, orderBy)
    ).Traverse();

    // ---- Sorting through the walker (the way the app really calls the sorter) ----

    [Fact]
    public void SortBySize_Asc_UsesRealSizesOfChildren()
    {
        MakeFile("big", 300);
        MakeFile("small", 10);
        MakeFile("mid", 50);

        var tree = Walk(sortBy: SortByType.Size, orderBy: OrderByType.Asc);

        Assert.Equal(["small", "mid", "big"], ChildNames(tree));
    }

    [Fact]
    public void SortBySize_Desc_UsesRealSizesOfChildren()
    {
        MakeFile("big", 300);
        MakeFile("small", 10);
        MakeFile("mid", 50);

        var tree = Walk(sortBy: SortByType.Size, orderBy: OrderByType.Desc);

        Assert.Equal(["big", "mid", "small"], ChildNames(tree));
    }

    [Fact]
    public void SortByModified_UsesRealTimestampsOfChildren()
    {
        MakeFile("newest", 1, new DateTime(2022, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        MakeFile("oldest", 1, new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        MakeFile("middle", 1, new DateTime(2021, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        Assert.Equal(
            ["oldest", "middle", "newest"],
            ChildNames(Walk(sortBy: SortByType.Modified, orderBy: OrderByType.Asc))
        );
        Assert.Equal(
            ["newest", "middle", "oldest"],
            ChildNames(Walk(sortBy: SortByType.Modified, orderBy: OrderByType.Desc))
        );
    }

    [Fact]
    public void SortBySize_AppliesToNestedDirectoriesToo()
    {
        MakeFile("d/b", 5);
        MakeFile("d/a", 50);

        var tree = Walk(sortBy: SortByType.Size, orderBy: OrderByType.Asc);

        var inner = tree.Where(n => n.Depth == 2).Select(n => n.Name).ToArray();
        Assert.Equal(["b", "a"], inner);
    }

    // ---- Structure ----

    [Fact]
    public void EmptyDirectory_ReturnsOnlyRoot()
    {
        var tree = Walk();

        var root = Assert.Single(tree);
        Assert.True(root.IsDir);
        Assert.Equal(0, root.Depth);
    }

    [Fact]
    public void Connectors_And_Prefixes_AreCorrect()
    {
        MakeFile("a/x");
        MakeFile("b");

        var tree = Walk();

        // root, a, a/x, b
        Assert.Equal(["a", "x", "b"], ChildNames(tree));
        var a = tree[1];
        var x = tree[2];
        var b = tree[3];
        Assert.Equal("├── ", a.Connector);
        Assert.Equal("└── ", x.Connector);
        Assert.Equal("│   ", x.Prefix); // a is not last, so its column continues
        Assert.Equal("└── ", b.Connector);
        Assert.True(b.IsLast);
    }

    [Fact]
    public void MaxDepth_LimitsHowDeepTheTreeGoes()
    {
        MakeFile("a/b/c/deep.txt");

        var tree = Walk(maxDepth: 2);

        Assert.Equal(2, tree.Max(n => n.Depth));
        Assert.DoesNotContain(tree, n => n.Name == "deep.txt");
    }

    [Fact]
    public void MaxDepth_Zero_MeansUnlimited()
    {
        MakeFile("a/b/c/deep.txt");

        var tree = Walk(maxDepth: 0);

        Assert.Contains(tree, n => n.Name == "deep.txt");
    }

    [Fact]
    public void PathWithTrailingSeparator_UsesDirectoryNameAsRoot()
    {
        MakeFile("child");

        var tree = Walk(path: Root + Path.DirectorySeparatorChar);

        Assert.Equal(new DirectoryInfo(Root).Name, tree[0].Name);
        Assert.Equal(["child"], ChildNames(tree));
    }

    [Fact]
    public void NamesWithSpacesAndUnicode_AreListed()
    {
        MakeFile("my file.txt");
        MakeFile("ünïcödé 日本語.txt");

        var tree = Walk();

        Assert.Equal(2, ChildNames(tree).Length);
        Assert.Contains("my file.txt", ChildNames(tree));
        Assert.Contains("ünïcödé 日本語.txt", ChildNames(tree));
    }

    // ---- Hostile filesystem situations ----

    [Fact]
    public void UnreadableDirectory_DoesNotCrash()
    {
        if (OperatingSystem.IsWindows())
            return;
        var locked = MakeDir("locked");
        MakeFile("visible.txt");
        File.SetUnixFileMode(locked, UnixFileMode.None);
        // Running as root ignores permissions; then there is nothing to test.
        if (CanList(locked))
            return;

        var tree = RunWithTimeout(() => Walk());

        Assert.Contains(tree, n => n.Name == "locked");
        Assert.Contains(tree, n => n.Name == "visible.txt");
    }

    [Fact]
    public void UnreadableDirectory_DoesNotCrash_WhenSortingBySize()
    {
        if (OperatingSystem.IsWindows())
            return;
        var locked = MakeDir("locked");
        MakeFile("visible.txt", 10);
        File.SetUnixFileMode(locked, UnixFileMode.None);
        if (CanList(locked))
            return;

        var tree = RunWithTimeout(() => Walk(sortBy: SortByType.Size));

        Assert.Contains(tree, n => n.Name == "locked");
    }

    [Fact]
    public void BrokenSymlink_DoesNotCrash_WhenSortingBySize()
    {
        if (OperatingSystem.IsWindows())
            return;
        MakeFile("real", 10);
        File.CreateSymbolicLink(Path.Combine(Root, "dangling"), Path.Combine(Root, "does-not-exist"));

        var tree = RunWithTimeout(() => Walk(sortBy: SortByType.Size));

        Assert.Contains(tree, n => n.Name == "dangling" && n.IsSymlink);
    }

    [Fact]
    public void SymlinkLoop_Terminates_And_IsNotFollowed()
    {
        if (OperatingSystem.IsWindows())
            return;
        MakeFile("sub/file.txt", 10);
        // sub/loop -> Root creates a cycle
        File.CreateSymbolicLink(Path.Combine(Root, "sub", "loop"), Root);

        var tree = RunWithTimeout(() => Walk(sortBy: SortByType.Size));

        var loop = Assert.Single(tree, n => n.Name == "loop");
        Assert.True(loop.IsSymlink);
        Assert.DoesNotContain(tree, n => n.Depth > loop.Depth);
    }

    private static bool CanList(string dir)
    {
        try
        {
            _ = Directory.GetFileSystemEntries(dir);
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }
}
