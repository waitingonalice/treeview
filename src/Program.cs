using System.CommandLine;
using Treeview.Options;

class Program
{
    public static int Main(string[] args) => BuildRootCommand().Parse(args).Invoke();

    // Separate from Main so tests can parse against the exact command line the app uses.
    internal static RootCommand BuildRootCommand()
    {
        var pathArg = PathOption.Create();
        var depthOpt = DepthOption.Create();
        var sortOpt = SortOption.Create();
        var orderOpt = OrderOption.Create();

        //Register the commands here
        var root = new RootCommand("TreeView - Display a directory tree view")
        {
            pathArg,
            depthOpt,
            sortOpt,
            orderOpt,
        };

        // Retrieve the result here
        root.SetAction(parseResult =>
        {
            var path = parseResult.GetValue(pathArg);
            var maxDepth = parseResult.GetValue(depthOpt);
            var sortBy = parseResult.GetValue(sortOpt);
            var orderBy = parseResult.GetValue(orderOpt);

            if (!Directory.Exists(path))
            {
                Console.Error.WriteLine($"Directory not found: {path}");
                return 1;
            }
            var tree = new DirectoryWalker(
                cwd: path,
                maxDepth: maxDepth,
                sorter: new FileSystemSorter(
                  sortBy,
                  orderBy
                )
            ).Traverse();

            TreePrinter.Print(tree);
            return 0;
        });
        return root;
    }
}
