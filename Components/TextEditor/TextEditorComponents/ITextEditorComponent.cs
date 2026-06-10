using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midnight_Commander.Components.TextEditor.TextEditorComponents
{
    public interface ITextEditorComponent
    {
        public TextEditor Editor { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        public void Draw();
    }
}
