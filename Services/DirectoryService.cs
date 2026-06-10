using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Midnight_Commander.Components;
using Midnight_Commander.FsItem;
using Midnight_Commander.Windows;

namespace Midnight_Commander.Services
{
    public class DirectoryService
    {
        public int LengthLimit { get; set; } = 35;
        public DirServiceResult ReadDirs(string path)
        {
            DirectoryInfo dirInfo;
            FileInfo[] files;
            DirectoryInfo[] dirs;

            dirInfo = new DirectoryInfo(path);
            files = dirInfo.GetFiles();
            dirs = dirInfo.GetDirectories();
            //try
            //{
            //    dirInfo = new DirectoryInfo(path);
            //    files = dirInfo.GetFiles();
            //    dirs = dirInfo.GetDirectories();
            //}
            //catch (UnauthorizedAccessException)
            //{
            //    Mess+
            //    DirectoryInfo dinfo = new DirectoryInfo(path);
            //    return this.ReadDirs(dinfo.Parent.FullName);

            //}
            //catch
            //{
            //    Console.SetCursorPosition(0, 25);
            //    Console.WriteLine("Cannot access folder ");
            //    return new DirServiceResult()
            //    {
            //        FSItems = [new FSItemInfo()],

            //        Headers = ["Name", "Size", "Modify Time"]
            //    };
            //}



            string[] headers = new string[3];
            //headers[0] = ".n";
            headers[0] = "Name";
            headers[1] = "Size";
            headers[2] = "Modify Time";
            List<FSItemInfo> itemlist = new List<FSItemInfo>();
            

            foreach (DirectoryInfo directory in dirs)
            {
                itemlist.Add(new FSItemInfo()
                {
                    FullPath = directory.FullName,
                    Name = "/" + directory.Name,
                    Size = 0,
                    ModifyTime = directory.LastWriteTime,
                    ObjectType = FSObjectTypeEnum.Folder
                });
            }

            foreach (FileInfo file in files)
            {
                itemlist.Add(new FSItemInfo()
                {
                    FullPath = file.FullName,
                    Name = file.Name,
                    Size = file.Length,
                    ModifyTime = file.LastWriteTime,
                    ObjectType = FSObjectTypeEnum.File
                });
            }

            return new DirServiceResult()
            {
                Headers = headers,
                FSItems = itemlist.ToArray()
            };


        }

        public DirServiceResult GetDrives()
        {
            DriveInfo[] drives = DriveInfo.GetDrives();


            string[] headers = new string[3];
            //headers[0] = ".n";
            headers[0] = "Name";
            headers[1] = "Size";
            headers[2] = "Modify Time";
            List<FSItemInfo> itemlist = new List<FSItemInfo>();

            foreach (DriveInfo drive in drives)
            {
                FSItemInfo item = new FSItemInfo()
                {
                    FullPath = drive.Name,
                    ModifyTime = DateTime.Now,
                    Name = drive.Name,
                    ObjectType = FSObjectTypeEnum.Drive,
                    Size = drive.TotalSize
                };
                itemlist.Add(item);
            }
            return new DirServiceResult()
            {
                Headers = headers,
                FSItems = itemlist.ToArray()
            };
        }


        public void CreateFSItem(FSItemInfo item)
        {

            if (item.ObjectType == FSObjectTypeEnum.File)
            {
                FileInfo finfo = new FileInfo(item.FullPath);
                finfo.Create().Close();
                
                
            }
            else if (item.ObjectType == FSObjectTypeEnum.Folder)
            {
                DirectoryInfo dinfo = new DirectoryInfo(item.FullPath);
                dinfo.Create();
            }
        }
        public void CopyFSItem(FSItemInfo item, string destination)
        {
            if (item.ObjectType == FSObjectTypeEnum.File)
            {
                FileInfo finfo = new FileInfo(item.FullPath);
                finfo.CopyTo(destination + @"\" + item.Name, true);
            }
            else if (item.ObjectType == FSObjectTypeEnum.Folder)
            {
                DirectoryInfo dinfo = new DirectoryInfo(destination + item.Name);
                dinfo.Create();
                CopyFolder(item.FullPath, destination + item.Name);
            }
        }
        public void RenameFSItem(FSItemInfo item, string newitemname)
        {

            string[] parts = item.FullPath.Split('\\');
            string path = "";
            for (int i = 0; i < parts.Length - 1; i++)
            {
                path += parts[i];
                path += @"\";
            }
            if (item.ObjectType == FSObjectTypeEnum.File)
            {
                FileInfo finfo = new FileInfo(item.FullPath);
                finfo.MoveTo(path + newitemname);
            }
            else if (item.ObjectType == FSObjectTypeEnum.Folder)
            {
                DirectoryInfo dinfo = new DirectoryInfo(item.FullPath);
                dinfo.MoveTo(path + @"\" + newitemname);
            }
        }
        private void CopyFolder(string sourcepath, string destination)
        {
            DirServiceResult result = this.ReadDirs(sourcepath);
            foreach (var item in result.FSItems)
            {
                if (item.ObjectType == FSObjectTypeEnum.File)
                {
                    FileInfo finfo = new FileInfo(sourcepath + @"\" + item.Name);
                    finfo.CopyTo(destination + @"\" + item.Name, true);
                }
                else if (item.ObjectType == FSObjectTypeEnum.Folder)
                {
                    DirectoryInfo dinfo = new DirectoryInfo(destination + item.Name);
                    dinfo.Create();
                    CopyFolder(sourcepath + item.Name, destination + @"\" + item.Name);
                }
            }
        }
        
        public void MoveFSItem(FSItemInfo item, string destination)
        {
            this.CopyFSItem(item, destination);
            this.DeleteFSItem(item);
        }

        public void DeleteFSItem(FSItemInfo item)
        { 
            if (item.ObjectType == FSObjectTypeEnum.File)
            {
                deleteFile(item);
            }
            else if (item.ObjectType == FSObjectTypeEnum.Folder)
            {
                deleteFolder(item.FullPath);
            }
        }
        private void deleteFile(FSItemInfo file)
        {
            FileInfo finfo = new FileInfo(file.FullPath);
            finfo.Delete();
            
        }
        private void deleteFolder(string folderpath)
        {
            DirServiceResult result = this.ReadDirs(folderpath);
            foreach (FSItemInfo item in result.FSItems)
            {
                if (item.ObjectType == FSObjectTypeEnum.File)
                {
                    deleteFile(item);
                }
                else if (item.ObjectType == FSObjectTypeEnum.Folder)
                {
                    deleteFolder(item.FullPath);
                }
            }
            DirectoryInfo dinfo = new DirectoryInfo(folderpath);
            dinfo.Delete();
        }

        public string CreatePath(Table t, int index)
        {
            string[] parts = t.FilePath.Split("\\");

            StringBuilder sb = new StringBuilder();

            if (index == 0)
            {
                for (int i = 0; i < parts.Length - 1; i++)
                {
                    sb.Append(parts[i]);
                    sb.Append("\\");
                }
            }
            else if (index > 0)
            {
                sb.Append(t.Result.FSItems[index - 1].FullPath);
            }
            return sb.ToString();
        }
        public List<Row> ToRows(DirServiceResult dirResult)
        {
            List<Row> rows = new List<Row>();
            foreach (FSItemInfo item in dirResult.FSItems)
            {
                Row row = new Row(toStringArr(item));
                rows.Add(row);
            }
            
            return rows;
            string[] toStringArr(FSItemInfo item)
            {
                //(directory.Name.Length > LengthLimit) ?
                //    @"/" + directory.Name[..LengthLimit] + "~" : @"/" + directory.Name,

                string[] values = new string[3];
                values[0] = item.Name.Length > LengthLimit ? item.Name[..LengthLimit] + "~" : item.Name;
                values[1] = this.formatSize(item.Size);
                values[2] = Math.Abs(item.ModifyTime.Month - DateTime.Now.Month) > 3 ?
                    item.ModifyTime.ToString("MMM") + " " + item.ModifyTime.Day.ToString().PadLeft(2, ' ') + "  " + item.ModifyTime.Year
                    :
                    item.ModifyTime.ToString("MMM") + " " + item.ModifyTime.Date.Day.ToString().PadLeft(2, ' ') + " " + item.ModifyTime.ToString("HH:mm");
                return values;
            }
        }
        

        private long GetFullDirectorySize(string directoryPath)
        {

            long result = 0;
            loopThroughFolders(directoryPath);
            if (directoryPath.Length < 4)
            {
                DriveInfo drive = new DriveInfo(directoryPath);
                result = drive.TotalSize - drive.TotalFreeSpace;
                return result;
            }

            void getFilesSize(string dirpath)
            {
                DirectoryInfo dinfo = new DirectoryInfo(dirpath);
                foreach (var file in dinfo.GetFiles())
                {
                    result += file.Length;
                }
            }
            void loopThroughFolders(string dirpath)
            {
                DirectoryInfo[] dirs;
                try
                {
                    dirs = new DirectoryInfo(dirpath).GetDirectories();
                }
                catch
                {
                    return;
                }


                if (dirs.Length > 0)
                {
                    foreach (var dir in dirs)
                    {
                        Console.WriteLine("going thru: " + dir);
                        getFilesSize(dirpath);
                        loopThroughFolders(dir.FullName);
                    }
                }
                else
                {
                    getFilesSize(dirpath);
                }
            }
            //if (result.ToString().Length > 8)
            //{
            //    result /= 1000;
            //}
            return result;
        
        }
        
        private string formatSize(long filesize)
        {
            int number = 1024;
            if (filesize.ToString().Length + 1 >= 15)
            {
                for (int i = 0; i < 3; i++)
                {
                    filesize /= number;
                }
                return filesize.ToString() + "G";
            }
            else if (filesize.ToString().Length + 1 >= 11)
            {
                for (int i = 0; i < 2; i++)
                {
                    filesize /= number;
                }
                return filesize.ToString() + "M";
            }
            else if (filesize.ToString().Length + 1 >= 7)
            {
                
                return (filesize / number).ToString() + "k";
            }
            else
            {
                return filesize.ToString();
            }
        }
        


        
    } 
}
