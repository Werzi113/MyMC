using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.FsItem
{
    public class FSItemInfo
    {
        public string FullPath { get; set; }
        public string Name { get; set; }
        public long Size { get; set; }
        public DateTime ModifyTime { get; set; }
        public FSObjectTypeEnum ObjectType { get; set; }


    }
}
