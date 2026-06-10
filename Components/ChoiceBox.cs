using Midnight_Commander.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Components
{
    public class ChoiceBox : IComponent
    {
        public delegate void ValueChangedDelegate(object value);

        public event ValueChangedDelegate ValueChanged;
        public ChoiceBox(string[] arrvalues)
        {
            values = arrvalues;
        }
        private object[] values;
        
        public int selected = 0;
        public int X { get; set; }
        public int Y { get; set; }
        public Window Window { get; set; }
        public bool IsFocused { get; set; }
        public ConsoleColor BackgroundColor { get; set; }
        public ConsoleColor ForegroundColor { get; set; }

        public void Draw()
        {
            if (IsFocused)
            {
                ConsoleHelper.ChangeConsoleColors(ConsoleColor.Black, ConsoleColor.White);
            }
            else
            {
                ConsoleHelper.ChangeComponentColor(this);
            }
            Console.SetCursorPosition(X, Y);
            Console.Write(values[selected]);

        }

        public void HandleKey(ConsoleKeyInfo info)
        {
            if (info.Key == ConsoleKey.Enter)
            {
                this.selected = (this.selected + 1) % this.values.Length;
                
            }
            this.ValueChanged?.Invoke(this.values[selected]);
        }
    }
}
