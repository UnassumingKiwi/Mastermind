using Mastermind.UI;
using Mastermind.UI.Models;

namespace Mastermind.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var running = true;

            var theme = new Theme(ConsoleColor.White, ConsoleColor.Black);
            var focused = new Theme(ConsoleColor.Black, ConsoleColor.White);

            Option[] options = [
                new Option("Alpha", () => { }, [ 'A', 'a' ]),
                new Option("Bravo", () => { }, [ 'B', 'b' ]),
                new Option("Charlie", () => { }, [ 'C', 'c' ]),
                new Option("Quit", () => running = false, ['Q', 'q'])
                ];

            var menu = new Menu("Please select an option...", theme, focused, options);

            Action callback = null;
            while (running)
            {
                menu.Print();
                var key = Console.ReadKey(true);

                if (callback is not null)
                {
                    if (key.Key == ConsoleKey.Enter)
                        callback();
                    else if (key.Key == ConsoleKey.Escape)
                    {
                        callback = null;
                        menu.FocusedOption = -1;
                    }
                    else
                        menu.TryGetCallback(key, out callback);
                }
                else
                    menu.TryGetCallback(key, out callback);
            }
        }
    }
}
