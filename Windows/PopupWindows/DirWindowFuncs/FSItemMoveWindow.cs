using Midnight_Commander.Components;
using Midnight_Commander.FsItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Windows.PopupWindows.DirWindowFuncs
{
    public class FSItemMoveWindow : PopupWindow
    {
        public FSItemInfo Source { get; set; }
        public string Destination { get; set; }

        public FSItemMoveWindow(int x, int y, FSItemInfo source, string destination)
        {

            X = x;
            Y = y;
            WindowWidth = 60;
            WindowHeight = 7;
            Source = source;
            Destination = destination;
            initializewindow();
        }

        private void initializewindow()
        {
            TextBox sourcetb = new TextBox()
            {
                IsFocused = true,
                Label = "Source",
                Size = 15,
                Value = Source.FullPath,
                X = X + 2,
                Y = Y + 2,
                ReadOnly = true
            };


            TextBox destinationtb = new TextBox()
            {
                IsFocused = false,
                Label = "Destination",
                Size = 15,
                Value = Destination,
                X = sourcetb.X + sourcetb.Size + 6,
                Y = Y + 2
            };
            destinationtb.ValueChanged += Destinationtb_ValueChanged;
            Button OKButton = new Button()
            {
                X = X + 2,
                Y = Y + 4,
                Label = "OK",

            };
            OKButton.Clicked += OKButton_Clicked;
            Button CancelButton = new Button()
            {
                X = X + 8,
                Y = Y + 4,
                Label = "Cancel"
            };
            CancelButton.Clicked += CancelButton_Clicked;
            components.Add(sourcetb);
            components.Add(destinationtb);
            components.Add(OKButton);
            components.Add(CancelButton);

        }


        private void Destinationtb_ValueChanged(string value)
        {
            Destination = value;
        }


        private void CancelButton_Clicked()
        {
            Application.CloseWindow(this);
        }

        private void OKButton_Clicked()
        {
            if (Source.ObjectType == FSObjectTypeEnum.Drive)
            {
                this.Application.OpenNewWindow(new MessageBox("Cannot move drive"));
                this.Application.CloseWindow(this);
                return;
            }
            try
            {
                service.MoveFSItem(Source, Destination);
            }
            catch (IOException)
            {
                Application.OpenNewWindow(new MessageBox("Cannot move, file already exists"));
            }
            Application.CloseWindow(this);
        }

        private void changeConsoleColors(ConsoleColor background, ConsoleColor foreground)
        {
            Console.BackgroundColor = background;
            Console.ForegroundColor = foreground;
        }
    }
}
