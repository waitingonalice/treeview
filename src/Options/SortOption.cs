using System.CommandLine;
using Treeview.Models;

namespace Treeview.Options;

enum SortByType
{
    Name,
    Size,
    Modified,
}

class SortOption : IOption<Option<SortByType>>
{
    public static Option<SortByType> Create() =>
        EnumOption.Create(
            cmd: ["--sort", "-s"],
            description: """
            The attribute to sort the tree view by.
            name = sort by name
            size = sort by size
            modified = sort by last modified date
            """,
            defaultValue: SortByType.Name
        );
}
