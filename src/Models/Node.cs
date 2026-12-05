namespace Treeview.Models;

record Node(
    string name, // track the current dir/file name to be displayed
    int depth,
    string path,
    bool isSymlink,
    bool isDir,
    string prefix,
    string connector,
    bool isLast
)
{
    public string Name = name;
    public int Depth = depth; // track the depth to determine how many spaces to indent
    public string Path = path; // track the full path to the current dir/file
    public bool IsSymlink = isSymlink; // a file is a link to another file. This flag is needed to avoid infinite loop
    public bool IsDir = isDir;
    public string Prefix = prefix; // The initial prefix to display for the current node. This is used to determine how many spaces to indent for the current node.
    public string Connector = connector; // The connector to display for the current node. This is used to determine how to connect the current node to its parent node.
    public bool IsLast = isLast; // whether it is the last sibling
}
