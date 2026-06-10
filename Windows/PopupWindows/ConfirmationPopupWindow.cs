using Midnight_Commander.Components;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Windows.PopupWindows
{
    
    public class ConfirmationPopupWindow : PopupWindow
    {
        public delegate void WindowClosedDelegate();
        private string message;
        
        public ConfirmationPopupWindow(string message, WindowClosedDelegate OKClicked, WindowClosedDelegate CloseClicked)
        {
            this.BackgroundColor = ConsoleColor.DarkRed;
            this.ForegroundColor = ConsoleColor.White;
            X = Console.WindowWidth / 2 - message.Length / 2;
            Y = Console.WindowHeight - 25;
            this.message = message;
            WindowWidth = Math.Max(message.Length, "| Yes | ".Length + " | No | ".Length + " | Cancel |".Length) + 7;
            WindowHeight = 6;
            
            initializeWindow(OKClicked, CloseClicked);
        }
        private void initializeWindow(WindowClosedDelegate OKClicked, WindowClosedDelegate CancelClicked)
        {
            LabelBox messagelb = new LabelBox()
            {
                IsFocused = false,
                Text = this.message,
                X = this.X + 3,
                Y = this.Y + 2
            };
            this.components.Add(messagelb);
            Button okbutton = new Button()
            {
                X = this.X + 3,
                Y = this.Y + 3,
                Label = "Yes",
                IsFocused = false,
            };
            okbutton.Clicked += () =>
            {
                OKClicked?.Invoke();
                this.Application.CloseWindow(this);
            };
            this.components.Add(okbutton);
            Button closebutton = new Button()
            {
                X = this.X + 11,
                Y = this.Y + 3,
                Label = "No",
                IsFocused = false
            };
            closebutton.Clicked += () =>
            { 
                CancelClicked?.Invoke();
                this.Application.CloseWindow(this);
            };
            this.components.Add(closebutton);
            Button cancelbutton = new Button()
            {
                X = this.X + 18,
                Y = this.Y + 3,
                Label = "Cancel",
                IsFocused = false
            };
            cancelbutton.Clicked += () => { this.Application.CloseWindow(this); };
            this.components.Add(cancelbutton);
            foreach (var component in this.components)
            {
                component.BackgroundColor = this.BackgroundColor;
                component.ForegroundColor = this.ForegroundColor;
            }
        }
        public override void Draw()
        {
            base.Draw();
            foreach (var item in this.components)
            {
                item.Draw();
            }
            ConsoleHelper.ChangeConsoleColors(ConsoleColor.White, ConsoleColor.DarkBlue);
        }
        
        
    }
}
