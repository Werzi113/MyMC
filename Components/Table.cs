using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Midnight_Commander.Services;
using Midnight_Commander.Windows;

namespace Midnight_Commander.Components
{
    public delegate void RowSelectedDelegate(int index, Table table);

    public class Table : IComponent
    {
        public int selected = 0;
        private int offset = 0;
        private int rowpos = 0;

        public event RowSelectedDelegate RowSelected;

        public bool IsFocused {  get; set; }
        public int X { get; set; } = 0;
        public int Y { get; set; } = 0;
        
        public string[] Headers { get; set; }

        public DirServiceResult Result { get; set; }

        //public List<FSItemInfo>
        
        public string FilePath { get; set; }

        public List<Row> Data { get; set; }

        public int Limit { get; set; } = 20;
        public ConsoleColor BackgroundColor { get; set; }
        public ConsoleColor ForegroundColor { get; set; }



        //"─", "│", "┌", "┐", "└", "┘", "├", "┤", "┬", "┴", "┼"


        public Table()
        {
            this.RowSelected += (int index, Table t) => { t.selected = 3; t.offset = 0; };
        }
 
        public void HandleKey(ConsoleKeyInfo info)
        {
            if (info.Key == ConsoleKey.UpArrow && selected > 0)
            {
                selected--;
                if (selected < offset)
                {
                    offset--;
                }
            }
            else if (info.Key == ConsoleKey.DownArrow && selected < Data.Count - 1)
            {
                selected++;
                if (selected >= offset + Limit)
                {
                    offset++;
                }
            }
            else if (info.Key == ConsoleKey.Enter)
            {
                string name = Data[selected].Values[0];
                if (name[0] == '/' || name[0] == '\\' || Result.FSItems[selected - 1].ObjectType == FsItem.FSObjectTypeEnum.Drive)
                {
                    
                    RowSelected?.Invoke(selected, this);
                    this.selected = 0;
                }
            }
        }

        public void Draw()
        {
            //this.SetTablePosition();
            this.rowpos = this.Y;
            int[] widths = Widths();
            ConsoleHelper.ChangeConsoleColors(ConsoleColor.White, ConsoleColor.DarkBlue);
            DrawLine(widths, 1);
            DrawRow(Headers, widths);
            
            
            for (int i = offset; i < Math.Min(offset + Limit, Data.Count); i++)
            {
                ConsoleHelper.ChangeConsoleColors(ConsoleColor.White, ConsoleColor.DarkBlue);
                Row row = Data[i];
                

                if (i == selected && IsFocused)
                {
                    ConsoleHelper.ChangeConsoleColors(ConsoleColor.Black, ConsoleColor.White);
                    
                }

                DrawRow(row.Values, widths);
            }
            ConsoleHelper.ChangeConsoleColors(ConsoleColor.White, ConsoleColor.DarkBlue);
            DrawLine(widths, 3);
            
        }

        private void DrawRow(string[] values, int[] widths)
        {
            
            int i = 0;
            Console.SetCursorPosition(this.X, this.rowpos);
            foreach (string item in values)
            {
                

                Console.Write($"│{item.PadRight(widths[i++], ' ')}");
            }
            Console.WriteLine("│");
            rowpos++;
        }

        private void DrawLine(int[] widths, short linepos) //1 = first, 2 = mid, 3 = last
        {
            
            string leftedge = "";
            string rightedge = "";
            if (linepos == 1)
            {
                leftedge = "┌";
                rightedge = "┐";
            }
            else if (linepos == 2)
            {
                leftedge = "├";
                rightedge = "┤";
            }
            else if (linepos == 3)
            {
                leftedge = "└";
                rightedge = "┘";
            }
            Console.SetCursorPosition(this.X, this.rowpos);
            foreach (int length in widths)
            {
                if (length == widths[1])
                {
                    if (linepos == 1)
                    {
                        leftedge = "┬";
                    }
                    else if (linepos == 3)
                    {
                        leftedge = "┴";
                    }
                }
                string dashes;
                if (linepos == 1 && length == widths[0])
                {
                    
                    dashes = FilePath.Length > widths[0] ? FilePath[..(widths[0] - 1)] + "~" : FilePath.PadRight(length, '─');
                }
                else
                {
                    dashes = "".PadRight(length, '─');
                }
                Console.Write($"{leftedge}{dashes}");
            }
            Console.WriteLine(rightedge);
            rowpos++;
        }
        private int[] Widths()
        {
            
            int[] widths = new int[Headers.Length];
            widths[0] = 36;
            widths[1] = 8;
            widths[2] = 12;
            return widths;
        }
    }
}
