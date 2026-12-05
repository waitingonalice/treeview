using System.CommandLine;
using Xunit;

/// <summary>Parse-level tests: which command lines are accepted, what values they produce, and which are rejected.</summary>
public class CliParsingTests
{
    private static ParseResult Parse(params string[] args) => Program.BuildRootCommand().Parse(args);

    private static string[] ErrorMessages(ParseResult result) =>
        result.Errors.Select(e => e.Message).ToArray();

    // ---- Defaults ----

    [Fact]
    public void NoArguments_UsesDefaults()
    {
        var result = Parse();

        Assert.Empty(result.Errors);
        Assert.Equal(".", result.GetValue<string>("path"));
        Assert.Equal(0, result.GetValue<int>("--depth"));
        Assert.Equal("Name", result.GetValue<object>("--sort")?.ToString());
        Assert.Equal("Asc", result.GetValue<object>("--order")?.ToString());
    }

    // ---- path argument ----

    [Theory]
    [InlineData("/some/dir")]
    [InlineData("relative/dir")]
    [InlineData("..")]
    [InlineData("dir with spaces")]
    public void Path_IsParsedAsGiven(string path)
    {
        var result = Parse(path);

        Assert.Empty(result.Errors);
        Assert.Equal(path, result.GetValue<string>("path"));
    }

    [Fact]
    public void Path_CanComeAfterOptions()
    {
        var result = Parse("--depth", "2", "/some/dir");

        Assert.Empty(result.Errors);
        Assert.Equal("/some/dir", result.GetValue<string>("path"));
        Assert.Equal(2, result.GetValue<int>("--depth"));
    }

    [Fact]
    public void Path_CanComeBeforeOptions()
    {
        var result = Parse("/some/dir", "--depth", "2");

        Assert.Empty(result.Errors);
        Assert.Equal("/some/dir", result.GetValue<string>("path"));
    }

    [Fact]
    public void TwoPaths_IsAnError()
    {
        var result = Parse("one", "two");

        Assert.NotEmpty(result.Errors);
    }

    // ---- --depth / -d ----

    [Theory]
    [InlineData("--depth", "0", 0)]
    [InlineData("--depth", "1", 1)]
    [InlineData("-d", "5", 5)]
    [InlineData("--depth", "100", 100)]
    public void Depth_AcceptsNonNegativeIntegers(string flag, string value, int expected)
    {
        var result = Parse(flag, value);

        Assert.Empty(result.Errors);
        Assert.Equal(expected, result.GetValue<int>("--depth"));
    }

    [Fact]
    public void Depth_Negative_IsRejectedWithClearMessage()
    {
        var result = Parse("--depth", "-1");

        Assert.Contains(ErrorMessages(result), m => m.Contains("non-negative"));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("1.5")]
    [InlineData("")]
    [InlineData("99999999999")] // overflows int
    public void Depth_NonInteger_IsRejected_WithoutThrowing(string value)
    {
        // Regression: the depth validator used to throw InvalidOperationException for non-numeric input.
        var result = Parse("--depth", value);

        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public void Depth_MissingValue_IsRejected()
    {
        var result = Parse("--depth");

        Assert.NotEmpty(result.Errors);
    }

    // ---- --sort / -s ----

    [Theory]
    [InlineData("--sort", "name", "Name")]
    [InlineData("--sort", "size", "Size")]
    [InlineData("--sort", "modified", "Modified")]
    [InlineData("-s", "size", "Size")]
    public void Sort_AcceptsKnownValues(string flag, string value, string expected)
    {
        var result = Parse(flag, value);

        Assert.Empty(result.Errors);
        Assert.Equal(expected, result.GetValue<object>("--sort")?.ToString());
    }

    [Theory]
    [InlineData("date")]
    [InlineData("")]
    [InlineData("1")]
    public void Sort_UnknownValue_IsRejected(string value)
    {
        var result = Parse("--sort", value);

        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public void Sort_MissingValue_IsRejected()
    {
        Assert.NotEmpty(Parse("--sort").Errors);
    }

    // ---- --order / -o ----

    [Theory]
    [InlineData("--order", "asc", "Asc")]
    [InlineData("--order", "desc", "Desc")]
    [InlineData("-o", "desc", "Desc")]
    public void Order_AcceptsKnownValues(string flag, string value, string expected)
    {
        var result = Parse(flag, value);

        Assert.Empty(result.Errors);
        Assert.Equal(expected, result.GetValue<object>("--order")?.ToString());
    }

    [Theory]
    [InlineData("up")]
    [InlineData("")]
    [InlineData("-1")]
    public void Order_UnknownValue_IsRejected(string value)
    {
        var result = Parse("--order", value);

        Assert.NotEmpty(result.Errors);
    }

    // ---- Combinations / unknown input ----

    [Fact]
    public void AllOptionsTogether_AreParsed()
    {
        var result = Parse("/dir", "-d", "3", "-s", "modified", "-o", "desc");

        Assert.Empty(result.Errors);
        Assert.Equal("/dir", result.GetValue<string>("path"));
        Assert.Equal(3, result.GetValue<int>("--depth"));
        Assert.Equal("Modified", result.GetValue<object>("--sort")?.ToString());
        Assert.Equal("Desc", result.GetValue<object>("--order")?.ToString());
    }

    [Fact]
    public void OptionOrder_DoesNotMatter()
    {
        var a = Parse("-o", "desc", "-s", "size", "-d", "2", "/dir");
        var b = Parse("/dir", "-d", "2", "-s", "size", "-o", "desc");

        Assert.Empty(a.Errors);
        Assert.Empty(b.Errors);
        Assert.Equal(a.GetValue<object>("--sort")?.ToString(), b.GetValue<object>("--sort")?.ToString());
        Assert.Equal(a.GetValue<object>("--order")?.ToString(), b.GetValue<object>("--order")?.ToString());
        Assert.Equal(a.GetValue<int>("--depth"), b.GetValue<int>("--depth"));
    }

    [Theory]
    [InlineData("/dir", "--unknown")]
    [InlineData("/dir", "-x")]
    [InlineData("/dir", "--depht", "2")] // typo
    public void UnknownOption_IsRejected(params string[] args)
    {
        Assert.NotEmpty(Parse(args).Errors);
    }

    [Fact]
    public void Depth_Repeated_IsRejected()
    {
        Assert.NotEmpty(Parse("--depth", "1", "--depth", "2").Errors);
    }

    [Theory]
    [InlineData("-d3")]
    [InlineData("--depth=3")]
    public void Depth_AttachedValueSyntax_IsAccepted(string arg)
    {
        var result = Parse(arg);

        Assert.Empty(result.Errors);
        Assert.Equal(3, result.GetValue<int>("--depth"));
    }

    [Theory]
    [InlineData("--sort", "Size")]
    [InlineData("--sort", "NAME")]
    [InlineData("--order", "DESC")]
    public void EnumValues_AreCaseSensitive(string flag, string value)
    {
        // Documents current behavior: only lowercase values are accepted.
        Assert.NotEmpty(Parse(flag, value).Errors);
    }

    [Theory]
    [InlineData("--version")]
    [InlineData("--help")]
    [InlineData("-h")]
    public void BuiltInFlags_AreAccepted(string flag)
    {
        Assert.Empty(Parse(flag).Errors);
    }

    // ---- Definitions (names, aliases, help text) ----

    [Fact]
    public void Options_HaveExpectedNamesAndAliases()
    {
        var root = Program.BuildRootCommand();
        var options = root.Options.ToDictionary(o => o.Name);

        Assert.Contains("-d", options["--depth"].Aliases);
        Assert.Contains("-s", options["--sort"].Aliases);
        Assert.Contains("-o", options["--order"].Aliases);
    }

    [Fact]
    public void EveryOptionAndArgument_HasADescription()
    {
        var root = Program.BuildRootCommand();

        Assert.All(root.Options.Where(o => o.Name is "--depth" or "--sort" or "--order"),
            o => Assert.False(string.IsNullOrWhiteSpace(o.Description), $"{o.Name} has no description"));
        Assert.All(root.Arguments,
            a => Assert.False(string.IsNullOrWhiteSpace(a.Description), $"{a.Name} has no description"));
    }

    [Fact]
    public void Root_HasExactlyOnePathArgument()
    {
        var root = Program.BuildRootCommand();

        var arg = Assert.Single(root.Arguments);
        Assert.Equal("path", arg.Name);
    }
}
