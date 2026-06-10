using Midnight_Commander.Components;
using Midnight_Commander.Components.TextEditor;
using Midnight_Commander.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Windows.PopupWindows.TextEditorFuncs
{
    public class TextEditorReplaceWindow : PopupWindow
    {
        private TextEditorService service = new TextEditorService();
        private string oldstring;
        private string newstring;
        private TextEditorWindow teditwindow;
        public TextEditorReplaceWindow(int x, int y, TextEditorWindow teditwindow)
        {
            Console.CursorVisible = false;
            WindowWidth = 50;
            WindowHeight = 7;
            X = x;
            Y = y;
            this.teditwindow = teditwindow;
            initializeWindow();
        }
        private void initializeWindow()
        {
            TextBox oldstringtb = new TextBox()
            {
                IsFocused = true,
                Label = "Old string",
                Value = "",
                X = X + 1,
                Y = Y + 1,
                Size = 15
            };
            oldstringtb.ValueChanged += Oldstringtb_ValueChanged;
            components.Add(oldstringtb);
            TextBox newstringtb = new TextBox()
            {
                IsFocused = false,
                Label = "New string",
                Value = "",
                X = X + 20,
                Y = Y + 1,
                Size = 15
            };
            newstringtb.ValueChanged += Newstringtb_ValueChanged;
            components.Add(newstringtb);
            Button OKButton = new Button()
            {
                X = X + 4,
                Y = Y + 3,
                Label = "OK",
            };
            OKButton.Clicked += OKButton_Clicked;
            components.Add(OKButton);
            Button CancelButton = new Button()
            {
                X = X + 12,
                Y = Y + 3,
                Label = "Cancel",
            };
            CancelButton.Clicked += CancelButton_Clicked;
            components.Add(CancelButton);
        }

        private void CancelButton_Clicked()
        {
            Application.CloseWindow(this);
            Console.CursorVisible = true;
        }

        private void OKButton_Clicked()
        {
            if (string.IsNullOrEmpty(oldstring))
            {
                Application.CloseWindow(this);
            }
            else
            {
                teditwindow.Editor.Text = service.ReplaceAll(teditwindow.Editor.Text, oldstring, newstring);
                Application.CloseWindow(this);
            }
            Console.CursorVisible = true;
        }

        private void Newstringtb_ValueChanged(string value)
        {
            newstring = value;
        }

        private void Oldstringtb_ValueChanged(string value)
        {
            oldstring = value;
        }
        public override void Draw()
        {
            base.Draw();

        }
    }
}
