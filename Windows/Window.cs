using Midnight_Commander.Components;
using Midnight_Commander.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Windows
{
    
    public abstract class Window
    {
        
        protected DirectoryService service = new DirectoryService();
        public int X { get; set; }
        public int Y { get; set; }
        
        protected int selected = 0;
        public Application Application { get; set; }

        public virtual void Draw()
        {
            
        }

        public virtual void HandleKey(ConsoleKeyInfo info)
        {
            
        }
    }
}
