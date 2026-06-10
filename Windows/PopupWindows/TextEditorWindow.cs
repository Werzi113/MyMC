using Midnight_Commander.Components;
using Midnight_Commander.Components.TextEditor;
using Midnight_Commander.Services;
using Midnight_Commander.Windows.PopupWindows.TextEditorFuncs;
using Midnight_Commander.Components.TextEditor.TextEditorComponents;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using Midnight_Commander.FsItem;

namespace Midnight_Commander.Windows.PopupWindows
{
    public class TextEditorWindow : PopupWindow
    {
        
        public TextEditor Editor { get; set; }
        public TextEditorService textEditorService = new TextEditorService();
        public FSItemInfo file;
        public TextEditorWindow(int x, int y, FSItemInfo file)
        {
            this.Header = "Editing " + file.Name;
            this.file = file;
            X = x;
            Y = y;
            WindowWidth = 120;
            WindowHeight = 25;
            Editor = new TextEditor(x + 1, y + 1, 120, 25, this.file);
            Editor.Text = textEditorService.ReadFile(file);
            if (Editor.Text.Count == 0)
            {
                this.Editor.Text.Add("");
            }
            Editor.IsFocused = true;
            Editor.SourceWindow = this;
            Editor.UpdateNavigationInfo();
            initializeWindow();
        }
        private void initializeWindow()
        {
            Button saveButton = new Button()
            {
                IsFocused = false,
                Label = "1 Save",
                X = 0,
                Y = 26,
                ShortCut = ConsoleKey.F1
            };
            saveButton.Clicked += SaveButton_Clicked;
            components.Add(saveButton);

            Button closeButton = new Button()
            {
                IsFocused = false,
                Label = "2 Close",
                ShortCut = ConsoleKey.F2,
                X = 11,
                Y = 26,
            };
            closeButton.Clicked += CloseButton_Clicked;
            components.Add(closeButton);

            Button replacebutton = new Button()
            {
                IsFocused = false,
                Label = "3 Replace",
                X = 23,
                Y = 26,
                ShortCut = ConsoleKey.F3,
            };
            replacebutton.Clicked += Replacebutton_Clicked;
            components.Add(replacebutton);

            Button searchbutton = new Button()
            {
                IsFocused = false,
                Label = "4 Search",
                X = 37,
                Y = 26,
                ShortCut = ConsoleKey.F4,
            };
            searchbutton.Clicked += Searchbutton_Clicked;
            components.Add(searchbutton);

            Button markbutton = new Button()
            {
                IsFocused = false,
                Label = "5 Mark",
                X = 50,
                Y = 26,
                ShortCut = ConsoleKey.F5,
            };
            markbutton.Clicked += Markbutton_Clicked;
            components.Add(markbutton);

            Button copybutton = new Button()
            {
                IsFocused = false,
                Label = "6 Copy",
                X = 61,
                Y = 26,
                ShortCut = ConsoleKey.F6
            };
            copybutton.Clicked += Copybutton_Clicked;
            components.Add(copybutton);

            Button movebutton = new Button()
            {
                IsFocused = false,
                Label = "7 Move",
                X = 72,
                Y = 26,
                ShortCut = ConsoleKey.F7,
            };
            movebutton.Clicked += Movebutton_Clicked;
            components.Add(movebutton);
        }

        private void Movebutton_Clicked()
        {
            this.Editor.Selection.Move();
        }

        private void Copybutton_Clicked()
        {
            this.Editor.Selection.Copy();
        }

        private void Markbutton_Clicked()
        {
            if (!Editor.Selection.Selecting)
            {
                this.Editor.Selection.Reset();
            }
            else
            {
                this.Editor.Selection.Selecting = false;
            }
        }

        private void Searchbutton_Clicked()
        {
            this.Application.OpenNewWindow(new TextEditorSearchWindow(this.WindowWidth /2 - 15, 6, this));
        }

        private void Replacebutton_Clicked()
        {
            this.Application.OpenNewWindow(new TextEditorReplaceWindow(this.X + 6, this.Y + 6, this));
        }
        private bool areListsSame(List<string> l1, List<string> l2)
        {
            if (l1.Count() != l2.Count())
            {
                return false;
            }
            for (int i = 0; i < l1.Count(); i++)
            {
                if (l1[i] != l2[i])
                {
                    return false;
                }
            }
            return true;
        }

        private void CloseButton_Clicked()
        {
            if (areListsSame(this.Editor.Text, this.textEditorService.ReadFile(file)))
            {
                this.Application.CloseWindow(this);
                Console.CursorVisible = false;
                return;
            }
            Application.Invalidate = true;
            void okclicked()
            {
                SaveButton_Clicked();
                this.Application.CloseWindow(this);
            }
            void cancelclicked()
            {
                this.Application.CloseWindow(this);
            }
            var confirmwindow = new ConfirmationPopupWindow("Do you want to save your changes to " + this.file.Name + " ?", okclicked, cancelclicked);
            
            this.Application.OpenNewWindow(confirmwindow);
            Console.CursorVisible = false;
        }

        private void SaveButton_Clicked()
        {
            textEditorService.Save(file, Editor.Text);
            Application.OpenNewWindow(new MessageBox("File was saved!"));
        }

        public override void Draw()
        {
            base.Draw();
            Editor.Draw();
        }
        public override void HandleKey(ConsoleKeyInfo info)
        {
            foreach (var item in components)
            {
                item.HandleKey(info);
            }
            Editor.HandleKey(info);
        }
    }
}
