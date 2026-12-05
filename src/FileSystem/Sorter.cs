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
                if (orderBy == OrderByType.Asc)
                    return [.. children.OrderBy(FileSystemHelper.GetSize)];
                return [.. children.OrderBy(FileSystemHelper.GetSize).Reverse()];

            default:
                if (orderBy == OrderByType.Asc)
                    return [.. children.OrderBy(entry => entry)];
                return [.. children.OrderBy(entry => entry).Reverse()];
        }
    }
}
