using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Components.TextEditor.TextEditorComponents
{
    public class Cursor : ITextEditorComponent
    {
        public TextEditor Editor { get; set; }
        public Cursor(TextEditor editor)
        {
            Console.CursorVisible = true;
            this.Editor = editor;
        }
        public int X { get; set; } = 0;
        public int Y { get; set; } = 0;
        


        public void Draw()
        {
            Console.SetCursorPosition(Editor.X + X, Editor.Y + Y);
        }
        public void MoveLeft(TextEditor te)
        {
            if (X == 0)
            {
                if (te.selectedrow == 0 && te.Xoffset == 0)
                {
                    return;
                }
                if (te.Xoffset > 0)
                {
                    te.Xoffset--;
                    //this.Cursor.X--;
                }
                else
                {
                    MoveUp(te);
                    te.AllingXOffset();
                }
            }
            else
            {
                X--;
            }
        }
        public void MoveRight(TextEditor te)
        {
            if (X + te.Xoffset == te.Text[te.selectedrow].Length)
            {
                //cursor is in bottom right corner
                if (Y == te.Text.Count() - 1)
                {
                    return;
                }
                //cursor is at the end of row
                else
                {
                    X = 0;
                    te.Xoffset = 0;
                    MoveDown(te);
                }
            }
            //cursor is at the end of row, but offset can be increased(there is still text outside window)
            else if (X == te.WindowWidth - 2)
            {
                if (te.Xoffset < te.Text[te.selectedrow].Length - te.WindowWidth + 2)
                {
                    te.Xoffset++;
                    //this.Cursor.X++;
                }
            }
            //cursor is somwhere in middle (not at the end)
            else
            {
                X++;
            }
        }
        public void MoveUp(TextEditor te)
        {
            if (Y == 0)
            {
                if (te.Yoffset > 0)
                {
                    te.Yoffset--;
                    if (te.Text[te.selectedrow].Length > X)
                    {
                        return;
                    }
                    te.AllingXOffset();
                }
            }
            else
            {
                Y--;
                if (te.Text[te.selectedrow].Length > X)
                {
                    return;
                }
                te.AllingXOffset();
            }
        }
        public void MoveDown(TextEditor te)
        {
            if (Y == te.WindowHeight - 3)
            {
                if (te.Yoffset < te.Text.Count() - te.WindowHeight + 2)
                {
                    te.Yoffset++;
                    if (te.Text[te.selectedrow].Length > X)
                    {
                        return;
                    }
                    te.AllingXOffset();
                }
            }
            else
            {
                if (te.selectedrow + 1 != te.Text.Count())
                {
                    Y++;
                }
                //if (te.selectedrow + 1 > te.WindowHeight - 3)
                if (te.Text[te.selectedrow].Length > X)
                {
                    return;
                }
                te.AllingXOffset();

            }
        }

        public void HandleKey(ConsoleKeyInfo info)
        {
            if (info.Key == ConsoleKey.UpArrow)
            {
                MoveUp(Editor);
            }
            else if (info.Key == ConsoleKey.DownArrow)
            {
                MoveDown(Editor);
            }
            else if (info.Key == ConsoleKey.LeftArrow)
            {
                MoveLeft(Editor);
            }
            else if (info.Key == ConsoleKey.RightArrow)
            {
                MoveRight(Editor);
            }
        }
    }
}
