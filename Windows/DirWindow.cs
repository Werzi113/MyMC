using Midnight_Commander.Windows.PopupWindows.DirWindowFuncs;
using Midnight_Commander.Windows.PopupWindows;
using Midnight_Commander.Components;
using Midnight_Commander.Services;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using Midnight_Commander.FsItem;


namespace Midnight_Commander.Windows
{
    public class DirWindow : Window
    {
        public List<Table> Tables = new List<Table>();
        public List<Button> Buttons = new List<Button>();
        
        

        public DirWindow(Application app)
        {
            this.Application = app;
            this.InitializeWindow();
        }
        public override void Draw()
        {
            foreach (var item in Tables)
            {
                item.Draw();
            }
            foreach (var item in Buttons)
            {
                item.Draw();
            }
            ConsoleHelper.ChangeConsoleColors(ConsoleColor.Black, ConsoleColor.DarkBlue);
        }
        private void InitializeWindow()
        {
            this.Tables.Add(makeTable(0, 0));
            this.Tables[0].IsFocused = true;
            this.Tables.Add(makeTable(60, 0));
            Button createButton = new Button()
            {
                X = 0,
                Y = 24,
                Label = "1 mk dir/file",
                ShortCut = ConsoleKey.F1
            };
            createButton.Clicked += createButton_Clicked;
            this.Buttons.Add(createButton);
            Button copybutton = new Button()
            {
                X = 18,
                Y = 24,
                Label = "2 cp dir/file",
                ShortCut = ConsoleKey.F2
            };
            copybutton.Clicked += Copybutton_Clicked;
            this.Buttons.Add(copybutton);
            Button deletebutton = new Button()
            {
                X = 36,
                Y = 24,
                Label = "3 delete dir/file",
                ShortCut = ConsoleKey.F3
            };
            deletebutton.Clicked += Deletebutton_Clicked;
            this.Buttons.Add(deletebutton);
            Button movebutton = new Button()
            {
                X = 58,
                Y = 24,
                Label = "4 move dir/file",
                ShortCut = ConsoleKey.F4
            };
            movebutton.Clicked += Movebutton_Clicked;
            this.Buttons.Add(movebutton);
            Button renameButton = new Button()
            {
                X = 78,
                Y = 24,
                Label = "5 rename dir/file",
                ShortCut = ConsoleKey.F5
            };
            renameButton.Clicked += RenameButton_Clicked;
            this.Buttons.Add(renameButton);
            Button viewbutton = new Button()
            {
                X = 100,
                Y = 24,
                Label = "6 view file",
                ShortCut = ConsoleKey.F6
            };
            viewbutton.Clicked += Viewbutton_Clicked;
            this.Buttons.Add(viewbutton);

        }

        private void Viewbutton_Clicked()
        {
            FSItemInfo file = new FSItemInfo();
            try
            {
                file = this.Tables[this.selected].Result.FSItems[this.Tables[this.selected].selected - 1];
            }
            catch { }
            if (file.ObjectType == FSObjectTypeEnum.File)
            {
                this.Application.OpenNewWindow(new TextEditorWindow(0, 0, file));
            }
        }

        private void RenameButton_Clicked()
        {
            if (this.Tables[this.selected].selected == 0)
            {
                this.Application.OpenNewWindow(new MessageBox("cannot rename item. Uknown source."));
                return;
            }
            FSItemInfo source = new FSItemInfo();
            source = this.Tables[this.selected].Result.FSItems[this.Tables[this.selected].selected - 1];
            this.Application.OpenNewWindow(new FSItemRenameWindow(9, 9, source));
        }

        private void Movebutton_Clicked()
        {
            if (this.Tables[selected].selected == 0)
            {
                this.Application.OpenNewWindow(new MessageBox("Cannot move item. Unkown source."));
                return;
            }
            FSItemInfo source = new FSItemInfo();
            source = this.Tables[selected].Result.FSItems[this.Tables[selected].selected - 1];
            this.Application.OpenNewWindow(new FSItemMoveWindow(9, 9, source, this.Tables[(selected + 1) % Tables.Count].FilePath) { Application = this.Application });
        
        }

        private void Deletebutton_Clicked()
        {
            
            Table t = this.Tables[selected];
            if (t.selected == 0)
            {
                this.Application.OpenNewWindow(new MessageBox("Cannot delete item. Unkown source."));
                return;
            }
            this.Application.OpenNewWindow(new FSItemDeleteWindow(6, 6, t.Result.FSItems[t.selected - 1]));
            t.selected = 0;
        }

        private void Copybutton_Clicked()
        {
            if (this.Tables[selected].selected == 0)
            {
                this.Application.OpenNewWindow(new MessageBox("Cannot copy item. Unkown source."));
                return;
            }
            FSItemInfo source = new FSItemInfo();
            source = this.Tables[selected].Result.FSItems[this.Tables[selected].selected - 1];
            this.Application.OpenNewWindow(new FSItemCopyWindow(9, 9, source, this.Tables[(selected + 1) % this.Tables.Count].FilePath) { Application = this.Application});
        }
        

        private Table makeTable(int x, int y)
        {
            this.service = new DirectoryService();
            Table t = new Table();
            t.FilePath = @"C:\";
            t.Result = service.ReadDirs(t.FilePath);
            t.Headers = t.Result.Headers;
            UpdateData(t);
            t.RowSelected += Table_RowSelected;
            t.X = x;
            t.Y = y;
            this.Application.ListWindowChanged += () => { if (t.FilePath.Length > 0) { this.UpdateTable(t); this.Application.Invalidate = true; } };
            return t;
        }
        private void UpdateData(Table table)
        {
            table.Data = service.ToRows(table.Result);
            table.Data.Insert(0, new Row(["/..", "UP--DIR", ""]));

        }
        private void UpdateTable(Table table)
        {
            try
            {
                table.Result = service.ReadDirs(table.FilePath);
            }
            catch
            {
                this.Application.OpenNewWindow(new MessageBox("Failed to access targeted directory"));
                DirectoryInfo dinfo = new DirectoryInfo(table.FilePath);
                table.Result = service.ReadDirs(dinfo.Parent.FullName);
                table.FilePath = dinfo.Parent.FullName;
            }
            UpdateData(table);
            this.Application.Invalidate = true;

            //this.components[selected].FilePath = filepath;
            
        }
        private void Table_RowSelected(int index, Table t)
        {
            if (t.FilePath.Length == 0 && index == 0)
            {
                return;
            }
            if (t.FilePath.Length == 0)
            {
                t.FilePath = service.CreatePath(t, index);
                this.UpdateTable(t);
                return;
            }
            if (t.FilePath.Length == 3 && index == 0)
            {
                t.Result = service.GetDrives();
                t.FilePath = "";
                this.Application.Invalidate = true;
                this.UpdateData(t);
                return;
            }
            if (t.FilePath[t.FilePath.Length - 1] == '/' || t.FilePath[t.FilePath.Length - 1] == '\\')
            {
                t.FilePath = t.FilePath[..(t.FilePath.Length - 1)];
            }


            //this.Application.ListWindowChanged += () => { this.UpdateTable(t); this.Application.Invalidate = true; };
            t.FilePath = service.CreatePath(t, index);
            this.UpdateTable(t);
        }
        //private string createPath(Table t, int index)
        //{
        //    string[] parts = t.FilePath.Split("\\");

        //    StringBuilder sb = new StringBuilder();
            
        //    if (index == 0)
        //    {
        //        for (int i = 0; i < parts.Length - 1; i++)
        //        {
        //            sb.Append(parts[i]);
        //            sb.Append("\\");
        //        }
        //    }
        //    else if (index > 0)
        //    {
        //        sb.Append(t.Result.DirectoryRows[index - 1].FullPath);
        //    }
        //    return sb.ToString();
        //}
        private void createButton_Clicked()
        {
            this.Application.OpenNewWindow(new FSItemCreateWindow(9, 9) { filepath = this.Tables[selected].FilePath});
        }

        private void switchFocusedTable()
        {
            this.selected = (this.selected + 1) % this.Tables.Count;
            foreach (var table in this.Tables)
            {
                table.IsFocused = false;
            }
            Tables[selected].IsFocused = true;
        }
        public override void HandleKey(ConsoleKeyInfo info)
        {
            if (info.Key == ConsoleKey.Tab)
            {
                switchFocusedTable();
            }
            else
            {
                this.Tables[this.selected].HandleKey(info);
                foreach (var item in this.Buttons)
                {
                    //if (info.Key == item.ShortCut)
                    
                        item.HandleKey(info);       
                }
            }
        }
    }
}
