using Midnight_Commander.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Midnight_Commander.Windows;
using Midnight_Commander.Windows.PopupWindows;
using System.Drawing;
using Midnight_Commander.FsItem;
using Midnight_Commander.Components.TextEditor.TextEditorComponents;
using System.Security.Principal;

namespace Midnight_Commander.Components.TextEditor
{
    public class TextEditor : IComponent
    {
        public TextEditorWindow SourceWindow { get; set; }
        public TextEditor(int x, int y, int width, int height, FSItemInfo file)
        {
            this.X = x;
            this.Y = y;
            this.WindowWidth = width;
            this.WindowHeight = height;
            this.Cursor = new Cursor(this);
            this.Selection = new Selection(this);
            this.Selection.Selecting = false;


            this.Components.Add(Selection);
            this.Components.Add(Cursor);
        }

        public List<ITextEditorComponent> Components { get; set; } = new List<ITextEditorComponent>();
        public int selectedrow
        {
            get
            {
                return this.Cursor.Y + this.Yoffset;
            }
        }

        public KeyValuePair<Point, string> FoundStringPair;
        public List<int> HighlightedLines = new List<int>();
        
        public int X { get; set; }
        public int Y { get; set; }
        public int Xoffset { get; set; } = 0;
        public int Yoffset { get; set; } = 0;
        public bool IsFocused { get; set; }
        public Cursor Cursor { get; set; }
        public int WindowWidth { get; set; }
        public int WindowHeight { get; set; }
        public Selection Selection;

        public List<string> Text { get; set; } = new List<string>();
        public ConsoleColor BackgroundColor { get; set; }
        public ConsoleColor ForegroundColor { get; set; }

        //resets the variables containing string searched by user
        private void resetSearchHighlights()
        {
            this.FoundStringPair = new KeyValuePair<Point, string>(new Point(-1, -1), "");
            this.HighlightedLines.Clear();
        }
        private void changeConsoleColors(ConsoleColor background, ConsoleColor foreground)
        {
            Console.BackgroundColor = background;
            Console.ForegroundColor = foreground;
        }
        public void Draw()
        {
            
            int y = Y;
            for (int i = Yoffset; i < Math.Min(WindowHeight + Yoffset - 2, this.Text.Count + Yoffset); i++)
            {
                changeConsoleColors(ConsoleColor.Cyan, ConsoleColor.Black);
                //changes colors for text found by "find all" button
                if (this.HighlightedLines.Contains(y + Yoffset))
                {
                    changeConsoleColors(ConsoleColor.DarkGreen, ConsoleColor.Black);
                }
                string item = this.Text[i];
                Console.SetCursorPosition(X, y++);
                //draws row where searched string was found using "find" button

                if (y + Yoffset == FoundStringPair.Key.Y)
                {
                    drawFoundStringLine(item);
                    continue;
                }
                if (string.IsNullOrEmpty(item) || Xoffset >= item.Length)
                {
                    Console.Write("");
                    continue;
                }
                //if row is too big, draws only part that fits into window
                if (item[Xoffset..item.Length].Length > this.WindowWidth - 2)
                {
                    item = item[Xoffset..(this.WindowWidth - 2 + Xoffset)];
                }
                //else draws the whole row
                else
                {
                    item = item[Xoffset..(item.Length)];
                }
                Console.Write(item);
                
            }
            changeConsoleColors(ConsoleColor.DarkBlue, ConsoleColor.White); 
            
            foreach (var item in this.Components)
            {
                item.Draw();
            }
        }
        public void drawSelectionRow(StringBuilder row)
        {
            if (Xoffset > this.Selection.X + row.Length || Xoffset + WindowWidth - 2 < this.Selection.X || row.Length == 0)
            {
                return;
            }
            int start = this.Selection.X + 1 - Xoffset;
            string selection = row.ToString();
            //= Math.Max(Xoffset, this.Selection.X);
            if (Xoffset > this.Selection.X)
            {
                start = 1;
                selection = selection[Xoffset..];

            }
            if (Xoffset + WindowWidth - 2 < this.Selection.X + row.Length)
            {
                selection = selection[..(Xoffset + WindowWidth - 2 - this.Selection.X)];
            }
            if (this.Selection.Y - Yoffset + 1 <= 0 || this.Selection.Y - Yoffset + 1 > this.WindowHeight - 2)
            {
                return;
            }

            Console.SetCursorPosition(start, this.Selection.Y - Yoffset + 1);
            ConsoleHelper.ChangeConsoleColors(ConsoleColor.Black, ConsoleColor.White);
            Console.Write(selection);

            
        }
        
        private void drawFoundStringLine(string line)
        {
            int x = 0;
            foreach (char c in line[Xoffset..(WindowWidth - 2)])
            {
                changeConsoleColors(ConsoleColor.Cyan, ConsoleColor.Black);
                if (x >= FoundStringPair.Key.X && x < FoundStringPair.Key.X + FoundStringPair.Value.Length)
                {
                    changeConsoleColors(ConsoleColor.Cyan, ConsoleColor.Red);
                }
                if (Xoffset < x)
                {
                    Console.Write(c);
                }
                x++;
            }
        }
        //alligns xoffset and cursor x position
        public void AllingXOffset()
        {
            if (Text[selectedrow].Length > WindowWidth - 2)
            {
                Xoffset = Text[selectedrow].Length - WindowWidth + 2;
                this.Cursor.X = WindowWidth - 2;
            }
            else
            {
                this.Xoffset = 0;
                this.Cursor.X = this.Text[selectedrow].Length;
            }

        }


        public void HandleKey(ConsoleKeyInfo info)
        {
            if (!this.IsFocused)
            {
                return;
            }
            
            string row = this.Text[selectedrow];

            if (info.Key == ConsoleKey.Backspace)
            {
                removeCharacterAt(row);
            }
            else if (info.Key == ConsoleKey.Escape)
            {
                resetSearchHighlights();
            }
            else if (info.Key == ConsoleKey.Home)
            {
                homeClicked();
            }
            else if (info.Key == ConsoleKey.End)
            {
                endClicked();
            }
            else if (info.Key == ConsoleKey.PageUp)
            {
                pgUpClicked(22);
            }
            else if (info.Key == ConsoleKey.PageDown)
            {
                pgDownClicked(22);
            }
            else if (info.Key == ConsoleKey.Tab)
            {
                insStrIntoRow(row, "    ");
            }
            else if (info.Key == ConsoleKey.Enter)
            {
                insEnter();
            }
            else if (info.KeyChar >= ' ')
            {
                insStrIntoRow(row, info.KeyChar.ToString());
            }
            this.Cursor.HandleKey(info);
            this.Selection.Update();
            UpdateNavigationInfo();
        }
        private void removeCharacterAt(string row)
        {
            if (this.Cursor.X + Xoffset == 0 && this.Cursor.Y == 0)
            {
                return;
            } 
            if (this.Cursor.X + Xoffset == 0)
            {
            this.Text[selectedrow - 1] = this.Text[selectedrow - 1] + row;
                this.Text.RemoveAt(selectedrow);

                this.Cursor.MoveLeft(this);
                this.Cursor.X = this.Text[selectedrow].Length - Xoffset - row.Length;
            }
            else if (this.Cursor.X + Xoffset > 0)
            {
                row = row.Remove(this.Cursor.X + Xoffset - 1, 1);
                this.Text[selectedrow] = row;

                this.Cursor.MoveLeft(this);
            }
            
            
            /*if (this.Cursor.X + Xoffset == 0 && selectedrow == 0)
            {
                return;
            }
            else if (this.Cursor.X + Xoffset == 0)
            {
                if (this.Text[selectedrow - 1].Length + row.Length > this.WindowWidth - 2)
                {
                    Xoffset = this.Text[selectedrow - 1].Length + row.Length - this.WindowWidth + 2;
                }
                this.moveCursorLeft();
                this.Text[selectedrow - 1] = this.Text[selectedrow - 1] + row;
                this.Text.RemoveAt(selectedrow);
                if (this.Cursor.Y == 0 && Yoffset > 0)
                {
                    IncreaseOffset(-1, DimensionEnum.Y);
                    return;
                }
                this.moveCursorUp();
                return;
            }
            row = row.Remove(this.Cursor.X + Xoffset - 1, 1);
            if (this.Cursor.X == this.WindowWidth - 2 && Xoffset > 0)
            {
                IncreaseOffset(-1, DimensionEnum.X);
            }
            else
            {
                this.Cursor.Move(-1, 0);
            }
            this.Text[selectedrow] = row;
            */
        }

        private void insStrIntoRow(string row, string str)
        {
            row = row.Insert(this.Cursor.X + Xoffset, str);
            this.Text[selectedrow] = row;
            if (this.X + this.Cursor.X + str.Length >= this.WindowWidth)
            {
                Xoffset += str.Length;
                return;
            }
            this.Cursor.X += str.Length;
            if (this.Selection.X >= this.Cursor.X && this.Cursor.Y == this.Selection.Y)
            {
                this.Selection.X += str.Length;
            }
        }
        
        private void insEnter()
        {
            this.Text.Insert(selectedrow + 1, this.Text[selectedrow][(this.Cursor.X + Xoffset)..]);
            this.Text[selectedrow] = this.Text[selectedrow][..(this.Cursor.X + Xoffset)];
            this.Cursor.MoveDown(this);
            this.Cursor.X = 0;
        }
        
        public void UpdateNavigationInfo()
        {
            this.SourceWindow.Header = "Editing: " + this.SourceWindow.file.Name + SourceWindow.textEditorService.GetNavigationInfo(this);
        }
        private void pgDownClicked(int pageheight)
        {
            if (pageheight >= this.Text.Count)
            {
                return;
            }
            if (Yoffset + pageheight > this.Text.Count() - this.WindowHeight)
            {
                Yoffset = this.Text.Count() - this.WindowHeight;
                return;
            }
            Yoffset += pageheight;
        }
        private void pgUpClicked(int pageheight)
        {
            if (Yoffset - pageheight < 0)
            {
                Yoffset = 0;
                return;
            } 
            Yoffset -= pageheight;
        }
        private void endClicked()
        {
            if (this.Text[selectedrow].Length > this.WindowWidth - 2)
            {
                Xoffset = this.Text[selectedrow].Length - this.WindowWidth + 2;
                this.Cursor.X = this.WindowWidth - 2;
                return;
            }
            this.Cursor.X = this.Text[selectedrow].Length;
        }
        private void homeClicked()
        {
            if (Xoffset > 0)
            {
                Xoffset = 0;
                this.Cursor.X = 0;
                return;
            }
            this.Cursor.X = 0;
        }
        //gets character that is "on" cursor
        public char CharOnCursor()
        {
            return Text[selectedrow][Cursor.X + Xoffset];
        }
        public void CopyToCursorPos(string str)
        {
            Text[selectedrow] = Text[selectedrow].Insert(this.Cursor.X + this.Xoffset, str);
        }
        public void MoveToCursorPos(string str)
        {
            this.CopyToCursorPos(str);

            //if user is trying to move selection in one line
            if (this.Cursor.Y + this.Yoffset == this.Selection.Y && this.Cursor.X + this.Xoffset < this.Selection.X)
            {
                //after inserting the selection, selection.x relative to the text would change
                //if cursor is to the left of the selection, then selection x needs to be increased
                this.Selection.X += str.Length;
            }
            else if (this.Cursor.Y + this.Yoffset == this.Selection.Y && this.Cursor.X + this.Xoffset > this.Selection.X)
            {
                //after inserting the selection, selection.x relative to the text would change
                //if cursor is to the right of the selection, then selection x needs to be decreased
                this.Cursor.X -= str.Length;
            }
            //removes the selected chars on previous position
            this.Text[this.Selection.Y] = this.Text[this.Selection.Y].Remove(this.Selection.X, str.Length);

            //this cursor position is now the new selection position
            if (this.Selection.Y == this.Cursor.Y + this.Yoffset)
            {

                this.Selection.X = this.Cursor.X + this.Xoffset;
                if (this.Cursor.X + this.Xoffset > this.Selection.X)
                {
                    //after the removal, if the removal occured to the left of selection.X, it again changes relative to text
                    this.Cursor.X -= str.Length;
                }
                this.Selection.Y = this.Cursor.Y + this.Yoffset;
            }
            else
            {
                this.Selection.X = this.Cursor.X + this.Xoffset;
                this.Selection.Y = this.Cursor.Y + this.Yoffset;

            }
        }
    }
}
