using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms.Design;
using System.Windows.Forms.Design.Behavior;


namespace BufferTextBoxLibrary
{
    internal class BufferTextBoxDesigner : ControlDesigner
    {
        public override SelectionRules SelectionRules
        {
            get { return SelectionRules.LeftSizeable | SelectionRules.RightSizeable | SelectionRules.Moveable | SelectionRules.Visible; }
        }

        public override IList SnapLines
        {
            get
            {
                IList snapLines = base.SnapLines;

                int textBaseline = GetBaselineOffset();

                snapLines.Add(new SnapLine(SnapLineType.Baseline, textBaseline, SnapLinePriority.Medium));

                return snapLines;
            }
        }

        private int GetBaselineOffset()
        {
            BufferTextBox control = (BufferTextBox)this.Control;

            int fontAscent = control.Font.FontFamily.GetCellAscent(control.Font.Style);
            int lineSpacing = control.Font.FontFamily.GetLineSpacing(control.Font.Style);

            int textHeight = control.Font.Height;
            int topOffset = (control.ClientRectangle.Height - textHeight) / 2;

            return topOffset + (textHeight * fontAscent / lineSpacing);
        }
    }

}

