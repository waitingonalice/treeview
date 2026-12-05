using System.CommandLine;
using Treeview.Models;

namespace Treeview.Options;

class DepthOption : IOption<Option<int>>
{
    public static Option<int> Create()
    {
        var depthOpt = new Option<int>("--depth", "-d")
        {
            Description =
                "The maximum depth to display in the tree view. If not specified, the entire tree will be displayed.",
        };
        depthOpt.Validators.Add(result =>
        {
            // Only range-check values that parse. GetValueOrDefault<int>() throws on "abc";
            // non-numeric input is left for System.CommandLine's own conversion error.
            var raw = result.Tokens.FirstOrDefault()?.Value;
            if (int.TryParse(raw, out var depth) && depth < 0)
                result.AddError("Depth must be a non-negative integer.");
        });
        return depthOpt;
    }
}
