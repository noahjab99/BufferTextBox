using System;
using System.Collections.Generic;
using System.Windows.Forms.Design;


namespace BufferTextBoxLibrary
{
    internal class BufferTextBoxDesigner : ControlDesigner
    {
        public override SelectionRules SelectionRules
        {
            get { return SelectionRules.LeftSizeable | SelectionRules.RightSizeable | SelectionRules.Moveable | SelectionRules.Visible; }
        }
    }
}
