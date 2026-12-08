using Treeview.Options;

interface IFileSystemSorter
{
    string[] Sort(string[] children);
}

class FileSystemSorter(SortByType sortBy, OrderByType orderBy) : IFileSystemSorter
{
    private readonly SortByType sortBy = sortBy;
    private readonly OrderByType orderBy = orderBy;

    public string[] Sort(string[] items)
    {
        switch (this.sortBy)
        {
            case SortByType.Modified:
                if (this.orderBy == OrderByType.Asc)
                    return [.. items.OrderBy(File.GetLastWriteTime)];
                return [.. items.OrderBy(File.GetLastWriteTime).Reverse()];

            case SortByType.Size:
                string[] ordered = [.. items.OrderBy(FileSystemHelper.GetSize)];
                if (this.orderBy == OrderByType.Asc)
                    return ordered;
                var files = ordered.Where(path => !Directory.Exists(path)).Reverse();
                var dirs = ordered.Where(Directory.Exists);
                return [.. files, .. dirs];

            default:
                if (this.orderBy == OrderByType.Asc)
                    return [.. items.OrderBy(entry => entry)];
                return [.. items.OrderBy(entry => entry).Reverse()];
        }
    }
}
