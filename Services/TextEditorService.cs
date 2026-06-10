using Midnight_Commander.Components;
using Midnight_Commander.Components.TextEditor;
using Midnight_Commander.Components.TextEditor.TextEditorComponents;
using Midnight_Commander.FsItem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Midnight_Commander.Services
{
    public class TextEditorService
    {
        //returns the content of a file
        public List<string> ReadFile(FSItemInfo file)
        {
            List<string> result = new List<string>();
            using (StreamReader sr = new StreamReader(file.FullPath, Encoding.UTF8))
            {
                while (!sr.EndOfStream)
                {
                    result.Add(sr.ReadLine());
                }
            }
            return result;
        }
        //saves file
        public void Save(FSItemInfo file, List<string> newcontent)
        {
            using (FileStream filestream = File.Open(file.FullPath, FileMode.Open))
            {
                filestream.SetLength(0);
            }
            using (StreamWriter sw = new StreamWriter(file.FullPath))
            {
                foreach (var item in newcontent)
                {
                    sw.WriteLine(item);
                }
            }
        }
        //replaces all occurences of oldstring with newstring
        public List<string> ReplaceAll(List<string> sourcetext, string oldstring,  string newstring)
        {
            List<string> result = new List<string>();
            foreach (var item in sourcetext)
            {
                result.Add(item.Replace(oldstring, newstring));
            }
            return result;
        }
        //returns the navigation shown in header of texteditor
        public string GetNavigationInfo(TextEditor e)
        {
            return $"       {e.Cursor.X + e.Xoffset} L:[  {e.Yoffset}+{e.Cursor.Y + 1}  {e.Yoffset + e.Cursor.Y + 1}/{e.Text.Count()} ]" +
                   $" *({GetCurrentCharPosition(e.Text, e.Cursor, e.Xoffset, e.Yoffset)} / {GetFileLength(e.Text)}b)";
            //cursor.X + xoffset, "L:[  "{yoffset}+{cursor.y}"  yoffset+cursor.y/text.count
        }
        //returns number of characters in file
        public int GetFileLength(List<string> sourcetext)
        {
            int result = 0;
            foreach (var line in sourcetext)
            {
                foreach (char c in line)
                {
                    result++;
                }
            }
            return result;
        }
        //returns number of chars from start to cursor position
        public int GetCurrentCharPosition(List<string> sourcetext, Cursor cursor, int xoffset, int yoffset)
        {
            int result = 0;
            if (cursor.Y + yoffset == 0)
            {
                return sourcetext[0][..(cursor.X + xoffset)].Length;
            }

            foreach (var item in sourcetext[..(cursor.Y + yoffset)])
            {
                result += item.Length;
            }
            result += sourcetext[cursor.Y + yoffset][..(cursor.X + xoffset)].Length;
            return result;
            //int result = 0;
            //int y = 0;
            //int x;
            
            //foreach (var line in sourcetext)
            //{
            //    x = 0;
            //    //if (y < cursor.Y + yoffset)
            //    //{
            //    //    continue;
            //    //}
            //    foreach (char c in line)
            //    {
            //        //if (x > cursor.X + xoffset)
            //        //{
            //        //    continue;
            //        //}
            //        if (x == cursor.X + xoffset &&  y == cursor.Y + yoffset)
            //        {
            //            break;
            //        }
            //        result++;
            //        x++;
            //    }
            //    if (y == cursor.Y + yoffset)
            //    {
            //        break;
            //    }
            //    y++;
            //}
            //return result;
        }
        //returns list of ints (represents line where string was found)
        public List<int> FindAllStrings(List<string> sourcetext, string str)
        {
            List<int> result = new List<int>();
            int x = 0;
            foreach (var item in sourcetext)
            {
                if (item.Contains(str))
                {
                    result.Add(x + 1);
                }
                x++;
            }
            return result;
        }
        //returns position where searched string was found
        public Point FindString(List<string> sourcetext, Cursor cursor, string str)
        {
            Point result = new Point();
            if (sourcetext[cursor.Y][cursor.X..].Contains(str))
            {
                result.X = sourcetext[cursor.Y][cursor.X..].IndexOf(str) + cursor.X;
                result.Y = cursor.Y + 2;
                return result;
            }
            int y = 0;
            foreach (var item in sourcetext[(cursor.Y + 1)..])
            {
                if (item.Contains(str))
                {
                    result.X = item.IndexOf(str);
                    result.Y = cursor.Y + 1 + y + 2;
                    return result;
                }
                y++;
            }
            result.X = -1;
            result.Y = -1;
            return result;
        }
        
        
    
    }        
        //kopírování, přesouvání, search, výběr
}

