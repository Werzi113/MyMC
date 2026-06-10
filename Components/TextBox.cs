using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Midnight_Commander.Windows;

namespace Midnight_Commander.Components
{
    public delegate void ValueChangedDelegate(string value);

    public class TextBox : IComponent
    {
        public event ValueChangedDelegate ValueChanged;

        public bool ReadOnly { get; set; }
        public bool IsFocused { get; set; }

        public int X { get; set; }
        public int Y { get; set; }
        public List<char> ForbiddenChars { get; set; } = new List<char>();

        



        public string Label { get; set; } = "";

        public string Value { get; set; } = "";

        public int Size { get; set; } = 38;
        public ConsoleColor BackgroundColor { get; set; } = ConsoleColor.Green;
        public ConsoleColor ForegroundColor { get; set; } = ConsoleColor.Black;

        public void Draw()
        {
            
            Console.SetCursorPosition(X, Y);
            
            Console.WriteLine(this.Label);
            Console.SetCursorPosition(X, Y + 1);
            if (IsFocused)
            {
                ConsoleHelper.ChangeConsoleColors(ConsoleColor.Black, ConsoleColor.White);
            }
            else
            {
                ConsoleHelper.ChangeComponentColor(this);
            }
            if (this.Value.Length + 1 > this.Size)
            {
                Console.Write($"_{this.Value[(Value.Length - Size)..]}");
            }
            else
            {
                Console.Write($"_{this.Value.PadRight(this.Size, '_')}_");
            }
        }

        public void HandleKey(ConsoleKeyInfo info)
        {
            if (!ReadOnly)
            {
                if (info.Key == ConsoleKey.Backspace)
                {
                    if (!string.IsNullOrEmpty(Value))
                    {
                        this.Value = this.Value.Remove(this.Value.Length - 1);
                    }
                }
                else if (info.KeyChar >= ' ')
                {
                    foreach (char c in this.ForbiddenChars)
                    {
                        if (c == info.KeyChar)
                        {
                            return;
                        }
                    }
                    this.Value += info.KeyChar;
                }


                this.ValueChanged?.Invoke(Value);
            }
        }
    }
}
