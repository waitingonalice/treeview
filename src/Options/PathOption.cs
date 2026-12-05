using System.CommandLine;
using Treeview.Models;

namespace Treeview.Options;

class PathOption : IOption<Argument<string>>
{
    public static Argument<string> Create()
    {
        var pathArg = new Argument<string>("path")
        {
            Description = "The directory path to display the tree view for.",
            DefaultValueFactory = (_) => ".",
            Arity = ArgumentArity.ZeroOrOne,
        };
        return pathArg;
    }
}
