namespace Mastermind.UI.Models;
public struct Theme
{
    public ConsoleColor ForegroundColor;
    public ConsoleColor BackgroundColor;

    public Theme(ConsoleColor foregroundColor, ConsoleColor backgroundColor)
    {
        ForegroundColor = foregroundColor;
        BackgroundColor = backgroundColor;
    }
}
