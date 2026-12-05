using Xunit;

/// <summary>Base class that gives each test its own throwaway directory.</summary>
public abstract class TempDirTestBase : IDisposable
{
    protected string Root { get; }

    protected TempDirTestBase()
    {
        // GetFullPath + realpath-ish: on macOS the temp dir sits behind a /var -> /private/var symlink,
        // so resolve it to keep path comparisons honest.
        var tmp = Directory.ResolveLinkTarget(Path.GetTempPath().TrimEnd('/'), true)?.FullName
                  ?? Path.GetTempPath();
        Root = Path.Combine(tmp, "tv-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Root);
    }

    public void Dispose()
    {
        // Restore permissions that tests may have removed, otherwise cleanup fails.
        if (!OperatingSystem.IsWindows())
        {
            foreach (var dir in Directory.EnumerateDirectories(Root, "*", new EnumerationOptions
                     {
                         RecurseSubdirectories = true,
                         IgnoreInaccessible = true,
                         AttributesToSkip = FileAttributes.ReparsePoint,
                     }))
            {
                File.SetUnixFileMode(dir, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            }
        }
        Directory.Delete(Root, recursive: true);
    }

    protected string MakeFile(string relative, int bytes = 1, DateTime? modifiedUtc = null)
    {
        var path = Path.Combine(Root, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, new byte[bytes]);
        if (modifiedUtc is DateTime t)
            File.SetLastWriteTimeUtc(path, t);
        return path;
    }

    protected string MakeDir(string relative)
    {
        var path = Path.Combine(Root, relative);
        Directory.CreateDirectory(path);
        return path;
    }

    /// <summary>Runs <paramref name="action"/> and fails the test if it hangs (e.g. symlink loops).</summary>
    protected static T RunWithTimeout<T>(Func<T> action, int seconds = 10)
    {
        var task = Task.Run(action);
        Assert.True(task.Wait(TimeSpan.FromSeconds(seconds)), "operation did not finish (possible infinite loop)");
        return task.Result;
    }
}
