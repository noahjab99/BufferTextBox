using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;


namespace BufferTextBoxLibrary
{
    [Designer(typeof(BufferTextBoxDesigner))]
    public partial class BufferTextBox : Control
    {
        private char[] _buffer;
        private int _lastIndex;
        private int _caretIndex;
        private int _firstVisibleIndex;
        private Timer _caretTimer;
        private bool _caretVisible;
        private int _charWidth;
        private bool _maskInput;
        private BorderStyle _borderStyle;
        private const char MaskChar = '●';
        private readonly TextFormatFlags _textFormat;
        private const int _leftPadding = 2;

        [Category("Behavior")]
        [Description("Specifies whether to mask the input")]
        [DefaultValue(false)]
        public bool MaskInput
        {
            get => _maskInput;
            set
            {
                _maskInput = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [Description("Indicates whether the edit control should have a border")]
        [DefaultValue(BorderStyle.Fixed3D)]
        public BorderStyle BorderStyle
        {
            get => _borderStyle;
            set
            {
                _borderStyle = value;
                Invalidate();
            }
        }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string Text
        {
            get => "";
        }

        public int TextLength
        {
            get => _lastIndex + 1;
        }

        public BufferTextBox()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = SystemColors.Window;
            ForeColor = SystemColors.WindowText;
            Height = 20;
            Width = 100;

            _borderStyle = BorderStyle.Fixed3D;
            _buffer = null;
            _lastIndex = -1;
            _maskInput = false;
            _textFormat = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.Left | TextFormatFlags.VerticalCenter;
            _caretTimer = new Timer();
            _caretTimer.Tick += OnCaretTick;
            _caretTimer.Interval = 1000;
            _caretVisible = false;
            _firstVisibleIndex = 0;
            _charWidth = 0;
        }

        private void UpdateCarotIndex(int clickX)
        {
            _caretIndex = -1;

            for (int i = 0; i <= _lastIndex; i++)
            {
                if (clickX <= _leftPadding + (i * _charWidth))
                {
                    if (clickX >= (_leftPadding + (i * _charWidth) - (_charWidth / 2) - (Font.Height / 6)))
                    {
                        _caretIndex = i;
                    }
                    else
                    {
                        _caretIndex = i - 1;
                    }

                    break;
                }
            }

            if (_caretIndex == -1)
            {
                _caretIndex = _lastIndex + 1;
            }
            _caretIndex += _firstVisibleIndex;
        }

        public void BindBuffer(char[] buffer, int length)
        {
            _buffer = buffer;
            _lastIndex = length - 1;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            MeasureText();

        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            MeasureText();
            Height = Font.Height + 4;
            if (_borderStyle == BorderStyle.FixedSingle)
            {
                Height += 2;
            }
            else if (_borderStyle == BorderStyle.Fixed3D)
            {
                Height += 4;
            }
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            _caretTimer.Start();
            _caretVisible = true;
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            _caretTimer.Stop();
            _caretVisible = false;
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }


        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);
            Cursor = Cursors.IBeam;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left)
            {
                Focus();
                UpdateCarotIndex(e.Location.X);
                Invalidate();
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Left)
            {
                return true;
            }
            if (keyData == Keys.Right)
            {
                return true;
            }
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Back)
            {
                bool success = DeleteChar();
                if (success)
                {
                    base.OnTextChanged(e);
                    Invalidate();
                }
            }

            if (e.KeyCode == Keys.Left)
            {
                if (_caretIndex > 0)
                {
                    DecrementCaret();
                    Invalidate();
                }
            }

            if (e.KeyCode == Keys.Right)
            {
                if (_caretIndex <= _lastIndex)
                {
                    IncrementCaret();
                    Invalidate();
                }
            }
            
        }
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);

            if (_buffer != null && _lastIndex < (_buffer.Count() - 1) && !Char.IsControl(e.KeyChar))
            {
                bool success = Insert(_caretIndex, e.KeyChar);
                IncrementCaret();
                if (success)
                {
                    base.OnTextChanged(e);
                    Invalidate();
                }
                
            }
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);

            pe.Graphics.Clear(BackColor);

            // Draw border
            if (_borderStyle == BorderStyle.FixedSingle)
            {
                using (Pen pen = new Pen(Color.Black))
                {
                    pe.Graphics.DrawRectangle(pen, new Rectangle(0, 0, ClientRectangle.Width - 1, ClientRectangle.Height - 1));
                }
            }
            else if (_borderStyle == BorderStyle.Fixed3D)
            {
                ControlPaint.DrawBorder3D(pe.Graphics, ClientRectangle);
            }

            // Draw Text
            for (int i = _firstVisibleIndex; i <= _lastIndex && _buffer != null; i++)
            {
                string ch = char.ToString(_buffer[i]);
                if (_maskInput)
                {
                    ch = char.ToString(MaskChar);
                }

                Rectangle rect = new Rectangle(
                    _leftPadding + ((i - _firstVisibleIndex) * _charWidth),
                    0,
                    _charWidth,
                    Height);
                TextRenderer.DrawText(pe.Graphics, ch, Font, rect, Color.Black, _textFormat);
            }


            // Draw Caret
            if (_caretVisible)
            {
                using (Pen pen = new Pen(SystemColors.WindowText))
                {
                    pe.Graphics.DrawLine(
                        pen,
                        _leftPadding + ((_caretIndex - _firstVisibleIndex) * _charWidth),
                        2,
                        _leftPadding + ((_caretIndex - _firstVisibleIndex) * _charWidth),
                        Height - 2);
                }
            }
        }

        private bool Remove(int pos)
        {
            if (_lastIndex == -1 || pos < 0 || _buffer == null)
            {
                return false;
            }

            _buffer[pos] = '\0';
            while ((pos + 1 <= _lastIndex) && _buffer[pos + 1] != '\0')
            {
                _buffer[pos] = _buffer[pos + 1];
                _buffer[pos + 1] = '\0';
                pos += 1;
            }
            _lastIndex -= 1;
            return true;
        }

        private bool Insert(int pos, char ch)
        {
            if (_buffer == null || _lastIndex == _buffer.Count() - 1)
            {
                return false;
            }
            if (pos == _lastIndex + 1)
            {
                _buffer[pos] = ch;
            }
            while (ch != '\0' && pos <= _lastIndex + 1)
            {
                char tmp = _buffer[pos];
                _buffer[pos] = ch;
                ch = tmp;
                pos += 1;
            }
            _lastIndex += 1;
            return true;
        }

        private void IncrementCaret()
        {
            if (_caretIndex == _lastIndex + 1)
            {
                return;
            }

            _caretIndex += 1;

            if ((_caretIndex - _firstVisibleIndex) * _charWidth >= ClientRectangle.Width)
            {
                int shift = Math.Min(3, _lastIndex - _caretIndex);
                _firstVisibleIndex += shift;
            }

            ResetTimer();
        }

        private void DecrementCaret()
        {
            if (_caretIndex == 0)
            {
                return;
            }

            _caretIndex -= 1;

            if (_caretIndex - _firstVisibleIndex == 0)
            {
                int shift = Math.Min(3, _firstVisibleIndex);
                _firstVisibleIndex -= shift;
            }

            ResetTimer();
        }

        private bool DeleteChar()
        {
            bool success = Remove(_caretIndex - 1);
            DecrementCaret();
            if (_leftPadding + ((_lastIndex + 1 - _firstVisibleIndex) * _charWidth) < ClientRectangle.Width)
            {
                if (_firstVisibleIndex > 0)
                {
                    _firstVisibleIndex -= 1;
                }
            }
            return success;
        }

        private void ResetTimer()
        {
            _caretTimer.Stop();
            _caretTimer.Start();
            _caretVisible = true;
        }

        private void OnCaretTick(Object sender, EventArgs e)
        {
            _caretVisible = !_caretVisible;
            Invalidate();
        }

        private void MeasureText()
        {
            using (IDeviceContext graphics = CreateGraphics())
            {
                _charWidth = (int)(TextRenderer.MeasureText(graphics, "W", Font, Size.Empty, _textFormat).Width);
            }
        }
    }
}