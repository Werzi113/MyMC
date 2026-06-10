using Midnight_Commander.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Midnight_Commander.Services;
using Midnight_Commander.FsItem;

namespace Midnight_Commander.Windows.PopupWindows.DirWindowFuncs
{
    public class FSItemCreateWindow : PopupWindow
    {

        public string filepath { get; set; }

        private string newitemname = "new file";

        private FSObjectTypeEnum newitemobjecttype = FSObjectTypeEnum.File;




        public FSItemCreateWindow(int x, int y)
        {
            X = x;
            Y = y;
            WindowWidth = 42;
            WindowHeight = 7;
            initializeWindow();
        }

        private void initializeWindow()
        {


            ChoiceBox itemtypeChoicebox = new ChoiceBox([FSObjectTypeEnum.File.ToString(), FSObjectTypeEnum.Folder.ToString()])
            {
                X = X + 10,
                Y = Y + 4,
                IsFocused = false,
                Window = this,

            };

            itemtypeChoicebox.ValueChanged += itemtypeChoicebox_ValueChanged;
            TextBox textBox = new TextBox()
            {
                Label = "Name",
                X = X + 1,
                Y = Y + 1,
                IsFocused = true,
            };
            textBox.ValueChanged += TextBox_ValueChanged;
            Button okButton = new Button()
            {
                Label = "OK",
                X = X + 10,
                Y = Y + 5
            };
            okButton.Clicked += OkButton_Clicked;
            Button cancelButton = new Button()
            {
                Label = "Cancel",
                X = X + 20,
                Y = Y + 5
            };
            cancelButton.Clicked += CancelButton_Clicked;

            components.Add(textBox);
            components.Add(itemtypeChoicebox);

            components.Add(okButton);
            components.Add(cancelButton);
        }



        private void itemtypeChoicebox_ValueChanged(object value)
        {
            if ((string)value == FSObjectTypeEnum.File.ToString())
            {
                newitemobjecttype = FSObjectTypeEnum.File;
            }
            else if ((string)value == FSObjectTypeEnum.Folder.ToString())
            {
                newitemobjecttype = FSObjectTypeEnum.Folder;
            }

        }

        private void TextBox_ValueChanged(object value)
        {
            newitemname = (string)value;
        }

        private void OkButton_Clicked()
        {
            if (filepath.Length <= 0)
            {
                Application.OpenNewWindow(new MessageBox("Cannot create files/folders outside drives"));
                Application.CloseWindow(this);
                return;
            }
            FSItemInfo item = new FSItemInfo()
            {
                Name = newitemname
            };
            item.ObjectType = newitemobjecttype;
            item.FullPath = filepath + "\\" + newitemname;

            try
            {
                service.CreateFSItem(item);
            }
            catch
            {
                Application.OpenNewWindow(new MessageBox("Cannot create file in a system directory"));

            }


            Application.Invalidate = true;
            Application.CloseWindow(this);

        }

        private void CancelButton_Clicked()
        {
            Application.Invalidate = true;
            Application.CloseWindow(this);

        }

        //"─", "│", "┌", "┐", "└", "┘", "├", "┤", "┬", "┴", "┼"

        public override void Draw()
        {
            base.Draw();
            foreach (var item in components)
            {
                item.Draw();
            }
            ConsoleHelper.ChangeConsoleColors(ConsoleColor.White, ConsoleColor.DarkBlue);
        }
        private void changeConsoleColors(ConsoleColor background, ConsoleColor foreground)
        {
            Console.BackgroundColor = background;
            Console.ForegroundColor = foreground;
        }

    }
}
