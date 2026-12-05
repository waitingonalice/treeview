using Treeview.Models;
using Treeview.Options;

class DirectoryWalker(string cwd, int maxDepth, SortByType sortBy, OrderByType orderBy)
{
    private readonly string Cwd = cwd;
    private readonly int MaxDepth = maxDepth;
    private readonly SortByType SortBy = sortBy; // TODO: integrate sortorder logic
    private readonly OrderByType OrderBy = orderBy; // TODO: integrate sortorder logic

    private static string[] GetChildren(string path)
    {
        try
        {
            return [.. Directory.GetFileSystemEntries(path).OrderBy(entry => entry)];
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    public List<Node> Traverse()
    {
        var tree = new List<Node>();
        var stack = new Stack<Node>();
        // init the while loop
        string fullPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(this.Cwd));
        string name = new DirectoryInfo(fullPath).Name;
        stack.Push(
            new Node(
                name: name,
                depth: 0,
                path: fullPath,
                isSymlink: false,
                isDir: true,
                isLast: true,
                prefix: "",
                connector: ""
            )
        );

        while (stack.Count != 0)
        {
            var curr = stack.Pop();
            tree.Add(curr);

            // files and symlinks are leaves: never list (or size) their contents
            if (curr.IsSymlink || !curr.IsDir)
                continue;

            var children = FileSystemSorter.Sort(
                DirectoryWalker.GetChildren(curr.Path),
                this.SortBy,
                this.OrderBy
            );

            for (int i = children.Length - 1; i >= 0; i--)
            {
                string childPath = children[i];
                string child = Path.GetFileName(childPath);

                // a prefix is represented as a column.
                // child will inherit the parent prefix and display it for that particular row
                bool isLastChild = i == children.Length - 1;
                string childPrefix =
                    curr.Depth == 0 ? "" : curr.Prefix + (curr.IsLast ? "    " : "│   ");
                string childConnector = isLastChild ? "└── " : "├── ";

                int depth = curr.Depth + 1;
                if (this.MaxDepth > 0 && depth > this.MaxDepth)
                    continue;

                stack.Push(
                    new Node(
                        name: child,
                        depth: depth,
                        path: childPath,
                        isSymlink: FileSystemHelper.IsSymlink(childPath),
                        isDir: Directory.Exists(childPath),
                        isLast: isLastChild,
                        prefix: childPrefix,
                        connector: childConnector
                    )
                );
            }
        }
        return tree;
    }
}
