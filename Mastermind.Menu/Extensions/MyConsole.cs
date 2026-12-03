using Mastermind.UI.Models;

namespace Mastermind.UI.Extensions;
public static class MyConsole
{
    public static void WriteLine(string text, Theme theme)
    {
        Console.ForegroundColor = theme.ForegroundColor;
        Console.BackgroundColor = theme.BackgroundColor;

        Console.WriteLine(text);
    }

    public static void Write(string text, Theme theme)
    {
        Console.ForegroundColor = theme.ForegroundColor;
        Console.BackgroundColor = theme.BackgroundColor;

        Console.Write(text);
    }
}
