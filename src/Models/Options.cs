using System.CommandLine;

namespace Treeview.Models;

public interface IOption<TSymbol>
    where TSymbol : Symbol
{
    static abstract TSymbol Create();
}
