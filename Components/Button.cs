using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Midnight_Commander.Windows;

namespace Midnight_Commander.Components
{
    public class Button : IComponent
    {
        public delegate void ClickedDelegate();

        public event ClickedDelegate Clicked;

        public ConsoleKey ShortCut { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsFocused { get; set; }

        

        
        public string Label { get; set; }
        public ConsoleColor BackgroundColor { get; set; }
        public ConsoleColor ForegroundColor { get; set; }

        public void Draw()
        {
            Console.SetCursorPosition(X, Y);
            if (IsFocused)
            {
                ConsoleHelper.ChangeConsoleColors(ConsoleColor.Black, ConsoleColor.White);
            }
            else
            {
                ConsoleHelper.ChangeComponentColor(this);
            }
            Console.Write($"[ {Label} ]");
            Console.WriteLine();
        }

        public void HandleKey(ConsoleKeyInfo info)
        {
            if ((info.Key == ConsoleKey.Enter && IsFocused) || info.Key == this.ShortCut)
            {
                Clicked?.Invoke();
            }
        }
    }
}
