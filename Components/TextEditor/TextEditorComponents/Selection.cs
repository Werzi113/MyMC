using Midnight_Commander.Windows.PopupWindows.TextEditorFuncs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Midnight_Commander.Components.TextEditor.TextEditorComponents
{
    public class Selection : ITextEditorComponent
    {
        public TextEditor Editor { get; set; }
        public Selection(TextEditor editor)
        {
            this.Editor = editor;
            this.Reset();
        }
        public int X { get; set; }
        public int Y { get; set; }

        public List<StringBuilder> SelectedRows { get; set; } = new List<StringBuilder>();
        public bool Selecting { get; set; } = true;

        //length changes based on cursor position
        public void Update()
        {
            if (!Selecting)
            {
                return;
            }
            try
            {
                char c = Editor.CharOnCursor();
            }
            catch
            {
                this.Selecting = false;
                return;
            }
            int selectedrow = 0;
            //determines if user moved cursor left or right by comparing last pos of cur. (X + selectedchars.count()) and new pos of cursor
            if (X + SelectedRows[selectedrow].Length <= Editor.Cursor.X + Editor.Xoffset || this.X - Editor.Cursor.X + Editor.Xoffset == 1)
            {
                AddChar(SelectedRows[selectedrow]);
            }
            else if (X + SelectedRows[selectedrow].Length > Editor.Cursor.X + Editor.Xoffset || this.X - Editor.Cursor.X + Editor.Xoffset == -1)
            {
                RemoveChar(SelectedRows[selectedrow]);
            }
            //if (Editor.selectedrow > this.Y + this.SelectedRows.Count())
            //{
            //    AddLine();
            //}
            //else if (Editor.selectedrow < this.Y + this.SelectedRows.Count())
            //{
            //    //RemoveLine()
            //}
            //if (selectedrow > )
        }
        //adds character to selection
        private void AddChar(StringBuilder selectedChars)
        {
            if (Selecting)
            {
                //if user moves cur. to the left of selection starting point
                if (Editor.Cursor.X + Editor.Xoffset < X)
                {
                    X -= 1;
                    selectedChars.Insert(0, Editor.CharOnCursor());
                }
                //if user moves cur. to the right of selection starting point
                else if (Editor.Cursor.X + Editor.Xoffset >= X)
                {
                    selectedChars.Append(Editor.CharOnCursor());
                }
            }
        }
        private void RemoveChar(StringBuilder selectedChars)
        {
            if (selectedChars.Length == 0)
            {
                return;
            }
            if (Selecting)
            {
                //if user is to the left of the selection starting point and tries to remove character from selection
                if (this.X - Editor.Cursor.X + Editor.Xoffset == -1)
                {
                    selectedChars.Remove(0, 1);
                    X++;
                }
                //if user is to the right of the selection starting point and tries to remove character from selection
                else if (this.Editor.Cursor.X > X)
                {
                    selectedChars.Remove(selectedChars.Length - 1, 1);
                }
            }
        }
        private void RemoveLine()
        {

        }
        private void AddLine()
        {
            this.SelectedRows.Add(new StringBuilder());

        }
        public void Copy()
        {
            foreach (var item in SelectedRows)
            {
                this.Editor.CopyToCursorPos(item.ToString());
            }
            
        }
        public void Move()
        {
            foreach (var item in SelectedRows)
            {
                this.Editor.MoveToCursorPos(item.ToString());
            }
            
        }
        //public void Move()
        //{
        //    this.Copy();

        //    //if user is trying to move selection in one line
        //    if (this.Editor.Cursor.Y + this.Editor.Yoffset == Y && this.Editor.Cursor.X + this.Editor.Xoffset < this.X)
        //    {
        //        //after inserting the selection, selection.x relative to the text would change
        //        //if cursor is to the left of the selection, then selection x needs to be increased
        //        this.X += SelectedChars.Length;
        //    }
        //    else if (this.Editor.Cursor.Y + this.Editor.Yoffset == Y && this.Editor.Cursor.X + this.Editor.Xoffset > this.X)
        //    {
        //        //after inserting the selection, selection.x relative to the text would change
        //        //if cursor is to the right of the selection, then selection x needs to be decreased
        //        this.Editor.Cursor.X -= SelectedChars.Length;
        //    }
        //    //removes the selected chars on previous position
        //    this.Editor.Text[Y] = Editor.Text[Y].Remove(X, SelectedChars.Length);

        //    //this cursor position is now the new selection position
        //    if (Y == this.Editor.Cursor.Y + Editor.Yoffset)
        //    {
                
        //        X = this.Editor.Cursor.X + this.Editor.Xoffset;
        //        if (this.Editor.Cursor.X + this.Editor.Xoffset > X)
        //        {
        //            //after the removal, if the removal occured to the left of selection.X, it again changes relative to text
        //            this.Editor.Cursor.X -= SelectedChars.Length;
        //        }
        //        Y = this.Editor.Cursor.Y + this.Editor.Yoffset;
        //    }
        //    else
        //    {
        //        X = this.Editor.Cursor.X + this.Editor.Xoffset;
        //        Y = this.Editor.Cursor.Y + this.Editor.Yoffset;
        //    }
        //}
        public void Reset()
        {
            X = this.Editor.Cursor.X + this.Editor.Xoffset;
            Y = Editor.Cursor.Y + this.Editor.Yoffset;
            this.SelectedRows = new List<StringBuilder>();
            this.SelectedRows.Add(new StringBuilder());
            this.Selecting = true;
        }

        public void Draw()
        {
            foreach (var item in this.SelectedRows)
            {
                this.Editor.drawSelectionRow(item);
            }
            
            ConsoleHelper.ChangeConsoleColors(ConsoleColor.White, ConsoleColor.DarkBlue);
        }
    }
}

