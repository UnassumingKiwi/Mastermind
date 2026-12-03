using Mastermind.UI.Extensions;

namespace Mastermind.UI.Models;
public class Option
{
    public string Description;
    public Action Callback;
    public char[] SelectKeys;

    public Option(string description, Action callback, params char[] selectKeys)
    {
        SelectKeys = selectKeys;
        Description = description;
        Callback = callback;
    }

    public void Print(Theme theme)
    {
        MyConsole.WriteLine($"[{string.Join("", SelectKeys)}] {Description}", theme);
    }
}
