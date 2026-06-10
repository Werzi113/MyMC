using Midnight_Commander.Components;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Midnight_Commander.Windows.PopupWindows
{
    public class MessageBox : PopupWindow
    {
        private string msg;
        public MessageBox(string message)
        {
            this.msg = message;
            this.BackgroundColor = ConsoleColor.DarkGray;
            this.ForegroundColor = ConsoleColor.White;
            X = Console.WindowWidth / 2 - msg.Length / 2;
            Y = Console.WindowHeight - 25;
            this.initializeWindow();
            
        }
        public MessageBox(string message, MessageWindowTypeEnum type)
        {
            this.msg = message;


            X = Console.WindowWidth / 2 - msg.Length / 2;
            Y = Console.WindowHeight - 25;
            this.initializeWindow();
        }
        private void initializeWindow()
        {
            LabelBox messagelb = new LabelBox()
            {
                Text = msg,
                X = X + 4,
                Y = Y + 2,
            };
            LabelBox presskeylb = new LabelBox()
            {
                Text = "press any key to continue . . .",
                X = X + 4,
                Y = Y + 3,
            };
            components.Add(messagelb);
            components.Add(presskeylb);
            foreach (var item in components)
            {
                item.BackgroundColor = this.BackgroundColor;
                item.ForegroundColor = this.ForegroundColor;
            }
            WindowWidth = Math.Max(messagelb.Text.Length, presskeylb.Text.Length) + 7;
            WindowHeight = 6;
        }
        


        public override void HandleKey(ConsoleKeyInfo info)
        {
            Application.CloseWindow(this);
        }
    }
}
