using Midnight_Commander.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Midnight_Commander.Windows.PopupWindows.TextEditorFuncs
{
    public class TextEditorSearchWindow : PopupWindow
    {
        private string searchedstring = "";
        private TextEditorWindow teditwindow;

        public TextEditorSearchWindow(int x, int y, TextEditorWindow teditwindow)
        {
            Console.CursorVisible = false;
            WindowWidth = 50;
            WindowHeight = 6;
            X = x;
            Y = y;
            this.teditwindow = teditwindow;
            initializeWindow();
        }
        private void initializeWindow()
        {
            TextBox searchstringtb = new TextBox()
            {
                IsFocused = true,
                Label = "Enter search string:",
                Value = "",
                X = this.X + 1,
                Y = this.Y + 1,
            };
            searchstringtb.ValueChanged += Searchstringtb_ValueChanged;
            this.components.Add(searchstringtb);
            Button OKbutton = new Button()
            {
                IsFocused = false,
                Label = "OK",
                X = this.X + 3,
                Y = this.Y + 4,
            };
            OKbutton.Clicked += OKbutton_Clicked;
            this.components.Add(OKbutton);
            Button FindAllButton = new Button()
            {
                IsFocused = false,
                Label = "Find all",
                X = this.X + 10,
                Y = this.Y + 4,
            };
            FindAllButton.Clicked += FindAllButton_Clicked;
            this.components.Add(FindAllButton);
            Button CancelButton = new Button()
            {
                IsFocused = false,
                Label = "Cancel",
                X = this.X + 23,
                Y = this.Y + 4,
            };
            CancelButton.Clicked += CancelButton_Clicked;
            this.components.Add(CancelButton);

        }

        private void CancelButton_Clicked()
        {
            this.Application.CloseWindow(this);
            Console.CursorVisible = true;
        }

        private void OKbutton_Clicked()
        {
            this.teditwindow.Editor.FoundStringPair = new KeyValuePair<Point, string>(teditwindow.textEditorService.FindString(teditwindow.Editor.Text, teditwindow.Editor.Cursor, this.searchedstring), this.searchedstring);
            this.Application.CloseWindow(this);            
            Console.CursorVisible = true;
        }

        private void FindAllButton_Clicked()
        {
            this.teditwindow.Editor.HighlightedLines = this.teditwindow.textEditorService.FindAllStrings(this.teditwindow.Editor.Text, this.searchedstring);
            this.Application.CloseWindow(this);
            Console.CursorVisible = true;
        }

        private void Searchstringtb_ValueChanged(string value)
        {
            this.searchedstring = value;
        }
    }
}
