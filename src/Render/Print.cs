using Treeview.Models;

class TreePrinter
{
    public static void Print(List<Node> tree)
    {
        // Collect and register all paths from cwd
        foreach (var node in tree)
        {
            // Console.WriteLine($" Name: {node.Name}, prefix: {node.Prefix}");

            Console.Write(node.Prefix + node.connector);
            Console.ForegroundColor =
                node.IsSymlink ? ConsoleColor.Magenta
                : node.IsDir ? ConsoleColor.Cyan
                : ConsoleColor.DarkGray;
            Console.WriteLine(node.Name);
            Console.ResetColor();
        }
    }
}
