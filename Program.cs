using System.CommandLine;

class Node(
    string name,
    int depth,
    string path,
    bool isSymlink,
    bool isDir,
    string prefix,
    bool isLast
)
{
    public string Name = name; // track the current dir/file name to be displayed
    public int Depth = depth; // track the depth to determine how many spaces to indent
    public string Path = path; // track the full path to the current dir/file
    public bool IsSymlink = isSymlink; // a file is a link to another file. This flag is needed to avoid infinite loop
    public bool IsDir = isDir;
    public string Prefix = prefix; // what to draw when printing
    public bool IsLast = isLast; // whether it is the last sibling
}

class TreeView
{
    private string Cwd;
    private int MaxDepth;

    public TreeView(string cwd, int maxDepth)
    {
        this.Cwd = cwd;
        this.MaxDepth = maxDepth;
    }

    private static string[] GetChildren(string path)
    {
        try
        {
            return Directory
                .GetFileSystemEntries(path: path)
                .OrderBy(entry => entry)
                .Select(Path.GetFileName)
                .ToArray();
        }
        catch (DirectoryNotFoundException)
        {
            return [];
        }
    }

    private static bool IsSymlink(string path) => new FileInfo(path).LinkTarget != null;

    private List<Node> DFS(string cwd, int currDepth)
    {
        var tree = new List<Node>();
        var stack = new Stack<Node>();
        // init the while loop
        if (tree.Count == 0)
        {
            string fullPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(cwd));
            string name = new DirectoryInfo(fullPath).Name;

            stack.Push(
                new Node(
                    name: name,
                    depth: currDepth,
                    path: fullPath,
                    isSymlink: false,
                    isDir: true,
                    isLast: true,
                    prefix: ""
                )
            );
        }

        while (stack.Count != 0)
        {
            var curr = stack.Pop();
            tree.Add(curr);
            var children = TreeView.GetChildren(curr.Path);
            for (int i = children.Length - 1; i >= 0; i--)
            {
                var child = children[i];
                if (curr.IsSymlink || !curr.IsDir)
                    continue;
                string childPath = Path.Combine(curr.Path, child);
                // a prefix is represented as a column.
                // child will inherit the parent prefix and display it for that particular row
                string childPrefix =
                    curr.Depth == 0 ? "" : curr.Prefix + (curr.IsLast ? "    " : "│   ");
                int depth = curr.Depth + 1;
                if (this.MaxDepth > 0 && depth > this.MaxDepth)
                    continue;
                stack.Push(
                    new Node(
                        name: child,
                        depth: depth,
                        path: childPath,
                        isSymlink: TreeView.IsSymlink(childPath),
                        isDir: Directory.Exists(childPath),
                        isLast: i == children.Length - 1,
                        prefix: childPrefix
                    )
                );
            }
        }
        return tree;
    }

    public void PrintTree()
    {
        // Collect and register all paths from cwd
        var tree = this.DFS(cwd: this.Cwd, 0);
        foreach (var node in tree)
        {
            // Console.WriteLine($" Name: {node.Name}, prefix: {node.Prefix}");
            string connector =
                node.Depth == 0 ? ""
                : node.IsLast ? "└── "
                : "├── ";

            Console.Write(node.Prefix + connector);
            Console.ForegroundColor =
                node.IsSymlink ? ConsoleColor.Magenta
                : node.IsDir ? ConsoleColor.Cyan
                : ConsoleColor.DarkGray;
            Console.WriteLine(node.Name);
            Console.ResetColor();
        }
    }
}

class Program
{
    public static int Main(string[] args)
    {
        var pathArg = new Argument<string>("path")
        {
            Description = "The directory path to display the tree view for.",
            DefaultValueFactory = (_) => ".",
            Arity = ArgumentArity.ExactlyOne,
        };
        var depthOpt = new Option<int?>("--depth", "-d")
        {
            Description =
                "The maximum depth to display in the tree view. If not specified, the entire tree will be displayed.",
        };
        depthOpt.Validators.Add(result =>
        {
            if (result.GetValueOrDefault<int?>() is int depth && depth < 0)
                result.AddError("Depth must be a non-negative integer.");
        });

        var root = new RootCommand("TreeView - Display a directory tree view")
        {
            pathArg,
            depthOpt,
        };
        root.SetAction(parseResult =>
        {
            string? path = parseResult.GetValue(pathArg);
            int maxDepth = parseResult.GetValue(depthOpt) ?? 0;

            if (path == null)
            {
                Console.Error.WriteLine("Error: Path argument is required.");
                return 1;
            }
            if (!Directory.Exists(path))
            {
                Console.Error.WriteLine($"Directory not found: {path}");
                return 1;
            }

            new TreeView(cwd: path, maxDepth: maxDepth).PrintTree();
            return 0;
        });
        return root.Parse(args).Invoke();
    }
}
