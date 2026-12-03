using Mastermind.UI.Extensions;

namespace Mastermind.UI;
public class Menu
{
    public const string Confirm = "Press 'Enter' to select the highlighted option.";

    public string Prompt;
    public Theme Theme;
    public Theme FocusedTheme;
    public Option[] Options;
    public int FocusedOption = -1;

    public Menu(string prompt, Theme theme, Theme focusedTheme, params Option[] options)
    {
        Prompt = prompt;
        Theme = theme;
        FocusedTheme = focusedTheme;
        Options = options;
    }

    public void Print()
    {
        Console.ResetColor();
        Console.Clear();
        MyConsole.WriteLine(Prompt, Theme);

        for (var i = 0; i < Options.Length; i++)
            if (i == FocusedOption)
                Options[i].Print(FocusedTheme);
            else
                Options[i].Print(Theme);

        if (FocusedOption != -1)
        {
            Console.SetCursorPosition(0, Console.WindowHeight - 1);
            MyConsole.Write(Confirm, FocusedTheme);
        }
    }

    public bool TryGetCallback(ConsoleKeyInfo key, out Action callback)
    {
        callback = null;

        for (var i = 0; i < Options.Length; i++)
            if (Options[i].SelectKeys.Contains(key.KeyChar))
            {
                callback = Options[i].Callback;
                FocusedOption = i;
                return true;
            }

        return TryGetArrowKeyCallback(key, ref callback);
    }

    private bool TryGetArrowKeyCallback(ConsoleKeyInfo key, ref Action callback)
    {
        if (key.Key == ConsoleKey.UpArrow)
            if (FocusedOption <= 0)
                FocusedOption = Options.Length - 1;
            else
                FocusedOption--;
        else if (key.Key == ConsoleKey.DownArrow)
            FocusedOption = FocusedOption + 1 % Options.Length;

        if (FocusedOption != -1)
        {
            callback = Options[FocusedOption].Callback;
            return true;
        }

        return false;
    }
}
