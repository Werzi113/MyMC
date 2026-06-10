using Midnight_Commander.Components;
using Midnight_Commander.FsItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Windows.PopupWindows.DirWindowFuncs
{
    public class FSItemRenameWindow : PopupWindow
    {

        private FSItemInfo renameditem;
        private string newitemname;
        public FSItemRenameWindow(int x, int y, FSItemInfo renameditem)
        {
            X = x;
            Y = y;
            WindowWidth = 42;
            WindowHeight = 7;
            this.renameditem = renameditem;
            initializeWindow();
        }

        private void initializeWindow()
        {
            TextBox renametb = new TextBox()
            {
                X = X + 1,
                Y = Y + 1,
                IsFocused = true,
                Label = "New file name",
                Size = 20,
                Value = renameditem.Name,
                ForbiddenChars = { '/', '\\'}
            };
            renametb.ValueChanged += Renametb_ValueChanged;
            components.Add(renametb);
            Button OKButton = new Button()
            {
                X = X + 1,
                Y = Y + 3,
                Label = "OK",
            };
            OKButton.Clicked += OKButton_Clicked;
            components.Add(OKButton);
            Button CancelButton = new Button()
            {
                X = X + 8,
                Y = Y + 3,
                Label = "Cancel",
            };
            CancelButton.Clicked += CancelButton_Clicked;
            components.Add(CancelButton);
        }

        private void CancelButton_Clicked()
        {
            Application.CloseWindow(this);
        }

        private void OKButton_Clicked()
        {
            if (renameditem.Name == newitemname || newitemname is null)
            {
                this.Application.CloseWindow(this);
                return;
            }
            if (renameditem.ObjectType == FSObjectTypeEnum.Drive)
            {
                this.Application.OpenNewWindow(new MessageBox("Cannot rename drive"));
                this.Application.CloseWindow(this);
                return;
            }
            try
            {
                service.RenameFSItem(renameditem, newitemname);
            }
            catch
            {
                this.Application.OpenNewWindow(new MessageBox("Cannot rename item, something went wrong"));   
            }
            Application.CloseWindow(this);
        }

        private void Renametb_ValueChanged(string value)
        {
            newitemname = value;
        }
    }
}
