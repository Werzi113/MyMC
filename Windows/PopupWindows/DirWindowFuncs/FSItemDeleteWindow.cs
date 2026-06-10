using Microsoft.VisualBasic.FileIO;
using Midnight_Commander.Components;
using Midnight_Commander.FsItem;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Windows.PopupWindows.DirWindowFuncs
{
    public class FSItemDeleteWindow : PopupWindow
    {
        private FSItemInfo deleteditem;
        public FSItemDeleteWindow(int X, int Y, FSItemInfo item)
        {
            deleteditem = item;
            this.X = X;
            this.Y = Y;

            WindowWidth = Math.Max(item.Name.Length + 2 + "Are you sure, you want to delete ".Length, 20);
            WindowHeight = 4;
            initializeWindow();
        }
        private void initializeWindow()
        {
            LabelBox deleteditemlb = new LabelBox()
            {
                IsFocused = true,
                Text = "Are you sure, you want to delete " + deleteditem.Name,
                X = X + 1,
                Y = Y + 1
            };
            components.Add(deleteditemlb);
            Button OKbutton = new Button()
            {
                Label = "OK",
                X = X + 1,
                Y = Y + 2
            };
            OKbutton.Clicked += OKbutton_Clicked;
            components.Add(OKbutton);
            Button CancelButton = new Button()
            {
                Label = "Cancel",
                X = X + 8,
                Y = Y + 2
            };

            CancelButton.Clicked += CancelButton_Clicked;
            components.Add(CancelButton);
        }

        private void CancelButton_Clicked()
        {
            Application.CloseWindow(this);
        }

        private void OKbutton_Clicked()
        {
            if (deleteditem.ObjectType == FSObjectTypeEnum.Drive)
            {
                this.Application.OpenNewWindow(new MessageBox("Cannot delete drive"));
                this.Application.CloseWindow(this);
                return;
            }
            try
            {
                service.DeleteFSItem(deleteditem);
            }
            catch
            {
                this.Application.OpenNewWindow(new MessageBox("Cannot delete item, something went wrong"));
            }
            Application.CloseWindow(this);
        }
    }
}
