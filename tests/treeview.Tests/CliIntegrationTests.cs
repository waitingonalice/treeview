using Xunit;

/// <summary>
/// End-to-end tests: run the real Program.Main and check exit codes and output.
/// Console is process-wide state, so these share one collection and never run in parallel.
/// </summary>
[Collection("Console")]
public class CliIntegrationTests : TempDirTestBase
{
    private static (int Exit, string Out, string Err) Run(params string[] args)
    {
        var oldOut = Console.Out;
        var oldErr = Console.Error;
        var stdout = new StringWriter();
        var stderr = new StringWriter();
        Console.SetOut(stdout);
        Console.SetError(stderr);
        try
        {
            var exit = Program.Main(args);
            return (exit, stdout.ToString(), stderr.ToString());
        }
        finally
        {
            Console.SetOut(oldOut);
            Console.SetError(oldErr);
        }
    }

    // ---- path argument ----

    [Fact]
    public void ValidDirectory_ExitsZero_AndListsEntries()
    {
        MakeFile("alpha.txt");
        MakeFile("sub/beta.txt");

        var (exit, output, _) = Run(Root);

        Assert.Equal(0, exit);
        Assert.Contains("alpha.txt", output);
        Assert.Contains("sub", output);
        Assert.Contains("beta.txt", output);
    }

    [Fact]
    public void NoPath_DefaultsToCurrentDirectory()
    {
        // README promises: `tv` shows the whole tree of the current directory.
        MakeFile("in-cwd.txt");
        var previous = Environment.CurrentDirectory;
        Environment.CurrentDirectory = Root;
        try
        {
            var (exit, output, err) = Run();

            Assert.Equal(0, exit);
            Assert.Equal("", err);
            Assert.Contains("in-cwd.txt", output);
        }
        finally
        {
            Environment.CurrentDirectory = previous;
        }
    }

    [Fact]
    public void MissingDirectory_ExitsOne_WithMessage()
    {
        var missing = Path.Combine(Root, "does-not-exist");

        var (exit, _, err) = Run(missing);

        Assert.Equal(1, exit);
        Assert.Contains("Directory not found", err);
    }

    [Fact]
    public void PathThatIsAFile_ExitsOne()
    {
        var file = MakeFile("just-a-file.txt");

        var (exit, _, err) = Run(file);

        Assert.Equal(1, exit);
        Assert.Contains("Directory not found", err);
    }

    [Fact]
    public void EmptyDirectory_ExitsZero_AndPrintsOnlyRoot()
    {
        var (exit, output, _) = Run(Root);

        Assert.Equal(0, exit);
        Assert.Single(output.Split('\n', StringSplitOptions.RemoveEmptyEntries));
    }

    // ---- --depth ----

    [Fact]
    public void Depth_One_ShowsOnlyDirectChildren()
    {
        MakeFile("top.txt");
        MakeFile("a/b/deep.txt");

        var (exit, output, _) = Run(Root, "--depth", "1");

        Assert.Equal(0, exit);
        Assert.Contains("top.txt", output);
        Assert.Contains("a", output);
        Assert.DoesNotContain("deep.txt", output);
    }

    [Fact]
    public void Depth_Negative_ExitsNonZero_WithClearMessage()
    {
        var (exit, _, err) = Run(Root, "--depth", "-1");

        Assert.NotEqual(0, exit);
        Assert.Contains("non-negative", err);
    }

    [Fact]
    public void Depth_NotANumber_ExitsNonZero_InsteadOfCrashing()
    {
        // Regression: this used to throw an unhandled InvalidOperationException.
        var (exit, _, err) = Run(Root, "--depth", "abc");

        Assert.NotEqual(0, exit);
        Assert.Contains("--depth", err);
    }

    // ---- --sort / --order ----

    [Fact]
    public void SortBySize_Desc_PrintsLargestFirst()
    {
        MakeFile("small", 10);
        MakeFile("big", 3000);
        MakeFile("mid", 300);

        var (exit, output, _) = Run(Root, "--sort", "size", "--order", "desc");

        Assert.Equal(0, exit);
        Assert.True(output.IndexOf("big") < output.IndexOf("mid"));
        Assert.True(output.IndexOf("mid") < output.IndexOf("small"));
    }

    [Fact]
    public void SortByName_Desc_PrintsReverseAlphabetical()
    {
        MakeFile("a.txt");
        MakeFile("b.txt");
        MakeFile("c.txt");

        var (exit, output, _) = Run(Root, "-s", "name", "-o", "desc");

        Assert.Equal(0, exit);
        Assert.True(output.IndexOf("c.txt") < output.IndexOf("b.txt"));
        Assert.True(output.IndexOf("b.txt") < output.IndexOf("a.txt"));
    }

    [Fact]
    public void InvalidSortValue_ExitsNonZero_AndListsValidChoices()
    {
        var (exit, _, err) = Run(Root, "--sort", "weight");

        Assert.NotEqual(0, exit);
        Assert.Contains("size", err);
        Assert.Contains("modified", err);
    }

    [Fact]
    public void UnknownOption_ExitsNonZero()
    {
        var (exit, _, err) = Run(Root, "--bogus");

        Assert.NotEqual(0, exit);
        Assert.Contains("--bogus", err);
    }

    // ---- built-ins ----

    [Fact]
    public void Help_ExitsZero_AndDocumentsEveryOption()
    {
        var (exit, output, _) = Run("--help");

        Assert.Equal(0, exit);
        Assert.Contains("--depth", output);
        Assert.Contains("--sort", output);
        Assert.Contains("--order", output);
        Assert.Contains("path", output);
    }

    [Fact]
    public void Version_ExitsZero_AndPrintsSomething()
    {
        var (exit, output, _) = Run("--version");

        Assert.Equal(0, exit);
        Assert.False(string.IsNullOrWhiteSpace(output));
    }
}
