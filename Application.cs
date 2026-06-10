using Midnight_Commander.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Midnight_Commander.Windows;

namespace Midnight_Commander
{
    public delegate void ListWindowChangedDelegate();
    public class Application
    {        
        public event ListWindowChangedDelegate ListWindowChanged;
        public bool Invalidate { get; set; }
        public List<Window> Windows { get; set; } = new List<Window>();
        

        public Application()
        {
            this.Windows.Add(new DirWindow(this));
            this.Windows[0].Application = this;
        }
        public void HandleKey(ConsoleKeyInfo info)
        {
            this.Windows[this.Windows.Count - 1]. HandleKey(info);
        }
        public void Draw()
        {
            if (this.Invalidate) 
            {
                this.Invalidate = false;
                Console.Clear();
                foreach (var item in Windows)
                {
                    item.Draw();
                }
            }
            this.Windows[this.Windows.Count - 1].Draw();
        }
        
        public void OpenNewWindow(Window newWindow)
        {
            newWindow.Application = this;
            this.Windows.Add(newWindow);
        }
        public void CloseWindow(Window w)
        {
            this.Windows.Remove(w);
            this.Invalidate = true;
            this.ListWindowChanged?.Invoke();
        }
        
    }
}
