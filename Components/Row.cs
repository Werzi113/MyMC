using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Components
{
    public class Row
    {
        public string[] Values { get; set; }

        public Row(string[] values)
        {
            Values = values;
        }
    }
}
