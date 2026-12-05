using System.CommandLine;

namespace Treeview.Options;

static class EnumOption
{
    public static Option<T> Create<T>(string[] cmd, string description, T defaultValue)
        where T : struct, Enum
    {
        var option = new Option<T>(cmd[0], cmd[1..])
        {
            Description = description,
            DefaultValueFactory = (_) => defaultValue,
        };
        var enums = Enum.GetNames<T>().Select(n => n.ToLower()).ToArray();
        option.AcceptOnlyFromAmong(enums);
        return option;
    }
}
