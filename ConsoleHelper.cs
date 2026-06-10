using Midnight_Commander.Components;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Midnight_Commander
{
    public static class ConsoleHelper
    {
        public static void ChangeConsoleColors(ConsoleColor foreground, ConsoleColor background)
        {
            Console.ForegroundColor = foreground;
            Console.BackgroundColor = background;
        }
        public static void ChangeComponentColor(Components.IComponent component)
        {
            if (component.BackgroundColor == ConsoleColor.Black && component.ForegroundColor == ConsoleColor.Black)
            {
                ChangeConsoleColors(ConsoleColor.Black, ConsoleColor.Cyan);
                return;
            }
            ChangeConsoleColors(component.ForegroundColor, component.BackgroundColor);

        }
    }
}
