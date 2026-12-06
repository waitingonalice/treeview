using Treeview.Options;

class FileSystemSorter()
{
    public static string[] Sort(string[] children, SortByType sortBy, OrderByType orderBy)
    {
        switch (sortBy)
        {
            case SortByType.Modified:
                if (orderBy == OrderByType.Asc)
                    return [.. children.OrderBy(File.GetLastWriteTime)];
                return [.. children.OrderBy(File.GetLastWriteTime).Reverse()];

            case SortByType.Size:
                string[] ordered = [.. children.OrderBy(FileSystemHelper.GetSize)];
                if (orderBy == OrderByType.Asc)
                    return ordered;
                var files = ordered.Where(path => !Directory.Exists(path)).Reverse();
                var dirs = ordered.Where(Directory.Exists);
                return [.. files, .. dirs];

            default:
                if (orderBy == OrderByType.Asc)
                    return [.. children.OrderBy(entry => entry)];
                return [.. children.OrderBy(entry => entry).Reverse()];
        }
    }
}
