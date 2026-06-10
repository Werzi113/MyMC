using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Midnight_Commander.Components;

namespace Midnight_Commander.Windows.PopupWindows
{
    public abstract class PopupWindow : Window
    {
        public string Header { get; set; } = "";
        public int WindowWidth { get; set; }
        public int WindowHeight { get; set; }

        public ConsoleColor ForegroundColor { get; set; } = ConsoleColor.Black;
        public ConsoleColor BackgroundColor { get; set; } = ConsoleColor.Cyan;


        public List<IComponent> components = new List<IComponent>();

        
        public override void Draw()
        {
            if (!string.IsNullOrEmpty(Header))
            {
                ConsoleHelper.ChangeConsoleColors(ConsoleColor.White, ConsoleColor.DarkCyan);
            }
            else
            {
                ConsoleHelper.ChangeConsoleColors(ForegroundColor, BackgroundColor);
            }
            drawFirstLine(X, Y);
            ConsoleHelper.ChangeConsoleColors(ForegroundColor, BackgroundColor);
            for (int i = Y + 1; i < Y + WindowHeight - 1; i++)
            {
                drawMiddleLine(X, i);
            }
            drawLastLine(X, Y + WindowHeight - 1);
            //changeConsoleColors(ConsoleColor.White, ConsoleColor.DarkBlue);

            foreach (var item in components)
            {
                ConsoleHelper.ChangeComponentColor(item);
                item.Draw();
            }
            ConsoleHelper.ChangeConsoleColors(ConsoleColor.White, ConsoleColor.DarkBlue);
        }
        private void drawFirstLine(int X, int Y)
        {
            string dashes = "".PadRight(WindowWidth - 2 - Header.Length, '─');
            //string dashes = "".PadRight((WindowWidth - 1) / 2 - (Title.Length / 2), '─');
            Console.SetCursorPosition(X, Y);
            Console.Write("┌" + Header + dashes + "┐");
        }
        private void drawLastLine(int X, int Y)
        {
            Console.SetCursorPosition(X, Y);
            Console.Write("└" + "".PadRight(WindowWidth - 2, '─') + "┘");
        }
        private void drawMiddleLine(int X, int Y)
        {
            Console.SetCursorPosition(X, Y);
            Console.Write("│" + "".PadRight(WindowWidth - 2, ' ') + "│");
        }
        //"─", "│", "┌", "┐", "└", "┘", "├", "┤", "┬", "┴", "┼"
        public override void HandleKey(ConsoleKeyInfo info)
        {
            if (info.Key == ConsoleKey.Tab)
            {
                selected = (selected + 1) % components.Count;
                foreach (var component in components)
                {
                    component.IsFocused = false;
                }
                components[selected].IsFocused = true;
            }
            else
            {
                components[selected].HandleKey(info);
            }
        }
    }
}
