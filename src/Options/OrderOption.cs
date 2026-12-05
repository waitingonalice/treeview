using System.CommandLine;
using Treeview.Models;

namespace Treeview.Options;

enum OrderByType
{
    Asc = 1,
    Desc = -1,
}

class OrderOption : IOption<Option<OrderByType>>
{
    public static Option<OrderByType> Create() =>
        EnumOption.Create(
            cmd: ["--order", "-o"],
            description: """
            The order to display the tree view in.
            asc = ascending order
            desc = descending order
            """,
            defaultValue: OrderByType.Asc
        );
}
