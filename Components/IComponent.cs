using Midnight_Commander.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Components
{
    public interface IComponent
    {

        public int X { get; set; }
        public int Y { get; set; }
        public ConsoleColor BackgroundColor { get; set; }
        public ConsoleColor ForegroundColor { get; set; }

        
        

        public bool IsFocused { get; set; }
        public void HandleKey(ConsoleKeyInfo info);


        public void Draw(); 
    }
}
