using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Components
{
    public class LabelBox : IComponent
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsFocused { get; set; }

        public string Text { get; set; }
        public ConsoleColor BackgroundColor { get; set; }
        public ConsoleColor ForegroundColor { get; set; }

        

        public void Draw()
        {
            if (IsFocused)
            {
                ConsoleHelper.ChangeConsoleColors(ConsoleColor.White, ConsoleColor.Black);
            }
            ConsoleHelper.ChangeComponentColor(this);
            Console.SetCursorPosition(X, Y);
            Console.Write(Text);
            ConsoleHelper.ChangeConsoleColors(ConsoleColor.White, ConsoleColor.DarkBlue);
            
        }

        public void HandleKey(ConsoleKeyInfo info)
        {
            
        }
    }
}
