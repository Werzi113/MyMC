using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Midnight_Commander.Components;
using Midnight_Commander.FsItem;

namespace Midnight_Commander.Services
{
    public class DirServiceResult
    {
        public string[] Headers { get; set; }
        public FSItemInfo[] FSItems { get; set; }

    }
}
