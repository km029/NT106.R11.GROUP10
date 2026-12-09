using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    // Thanh soạn tin nhắn: nút like + ô nhập bo tròn + nút gửi.
    public partial class ChatComposerControl : UserControl
    {
        private const string MessagePlaceholder = "Aa";
        private bool _placeholderActive = true;

        internal event EventHandler SendClicked;
        internal event EventHandler LikeClicked;

        internal string MessageText
        {
            get { return _placeholderActive ? "" : (txtMessage.Text ?? ""); }
        }

        public ChatComposerControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            pnlInput.Resize += (s, e) => ApplyRoundedRegion(pnlInput, 20);
            btnSend.Resize += (s, e) => ApplyRoundedRegion(btnSend, 12);
            btnLike.Resize += (s, e) => ApplyRoundedRegion(btnLike, 20);

            ShowPlaceholder();

            this.HandleCreated += (s, e) =>
            {
                ApplyRoundedRegion(pnlInput, 20);
                ApplyRoundedRegion(btnSend, 12);
                ApplyRoundedRegion(btnLike, 20);
            };
        }

        internal void ClearMessage()
        {
            _placeholderActive = false;
            txtMessage.Text = "";
            txtMessage.ForeColor = ColorTranslator.FromHtml("#050505");
            txtMessage.Focus();
        }

        internal void SetSending(bool sending)
        {
            btnSend.Enabled = !sending;
            btnLike.Enabled = !sending;
        }

        internal void FocusMessage()
        {
            txtMessage.Focus();
        }

        private void ShowPlaceholder()
        {
            _placeholderActive = true;
            txtMessage.Text = MessagePlaceholder;
            txtMessage.ForeColor = ColorTranslator.FromHtml("#65676B");
        }

        private void HidePlaceholder()
        {
            if (!_placeholderActive) return;
            _placeholderActive = false;
            txtMessage.Text = "";
            txtMessage.ForeColor = ColorTranslator.FromHtml("#050505");
        }

        private void txtMessage_Enter(object sender, EventArgs e)
        {
            HidePlaceholder();
        }

        private void txtMessage_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtMessage.Text)) return;
            ShowPlaceholder();
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                SendClicked?.Invoke(this, EventArgs.Empty);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnLike_Click(object sender, EventArgs e)
        {
            LikeClicked?.Invoke(this, EventArgs.Empty);
        }

        private void pnlInput_Click(object sender, EventArgs e)
        {
            HidePlaceholder();
            txtMessage.Focus();
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null || control.Width <= 0 || control.Height <= 0) return;
            try
            {
                int d = radius * 2;
                var path = new GraphicsPath();
                Rectangle r = new Rectangle(0, 0, control.Width, control.Height);
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                control.Region = new Region(path);
            }
            catch { }
        }
    }
}
