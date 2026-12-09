using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    // Bong bóng tin nhắn (UserControl) dùng trong khung chat.
    public partial class MessageBubbleControl : UserControl
    {
        private bool _isMine;

        public MessageBubbleControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Resize += (s, e) => ApplyBubbleLayout();
        }

        internal void Bind(DirectMessageItem message, bool isMine)
        {
            if (message == null) return;
            _isMine = isMine;

            lblMessage.Text = message.Content ?? "";
            DateTime local = message.CreatedAt == DateTime.MinValue
                ? DateTime.Now
                : (message.CreatedAt.Kind == DateTimeKind.Utc ? message.CreatedAt.ToLocalTime() : message.CreatedAt);
            lblTime.Text = local.ToString("HH:mm");

            if (isMine)
            {
                pnlBubble.BackColor = ColorTranslator.FromHtml("#0084FF");
                lblMessage.ForeColor = Color.White;
                lblTime.ForeColor = Color.FromArgb(220, 235, 255);
            }
            else
            {
                pnlBubble.BackColor = ColorTranslator.FromHtml("#F0F2F5");
                lblMessage.ForeColor = ColorTranslator.FromHtml("#050505");
                lblTime.ForeColor = ColorTranslator.FromHtml("#65676B");
            }

            ApplyBubbleLayout();
        }

        private void ApplyBubbleLayout()
        {
            if (pnlBubble == null || lblMessage == null || lblTime == null) return;

            int rowWidth = Math.Max(220, this.Width);
            int safeMargin = 0;
            float dpiScale = Math.Max(1f, this.DeviceDpi / 96f);
            int maxBubbleWidth = Math.Max(160, Math.Min((int)Math.Round(540 * dpiScale), rowWidth - 8));
            int innerMaxWidth = Math.Max(60, maxBubbleWidth - pnlBubble.Padding.Horizontal - 2);

            pnlBubble.AutoSize = false;
            pnlBubble.MaximumSize = new Size(maxBubbleWidth, 0);
            lblMessage.MaximumSize = new Size(innerMaxWidth, 0);
            pnlBubble.PerformLayout();

            int contentW = Math.Max(lblMessage.PreferredWidth, lblTime.PreferredWidth);
            int bubbleW = Math.Min(maxBubbleWidth, Math.Max(64, contentW + pnlBubble.Padding.Horizontal + 8));
            int bubbleH = Math.Max(42, pnlBubble.Padding.Vertical + lblMessage.PreferredHeight + lblTime.PreferredHeight + 6);

            pnlBubble.Size = new Size(bubbleW, bubbleH);
            pnlBubble.Top = 2;
            pnlBubble.Left = _isMine
                ? Math.Max(safeMargin, rowWidth - bubbleW - safeMargin)
                : safeMargin;

            this.Height = pnlBubble.Height + 8;
            ApplyRoundedRegion(pnlBubble, 16);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null || control.Width <= 4 || control.Height <= 4) return;
            try
            {
                int r = Math.Min(radius, Math.Min(control.Width / 2, control.Height / 2));
                int d = Math.Max(2, r * 2);
                using (var path = new GraphicsPath())
                {
                    Rectangle rect = new Rectangle(0, 0, control.Width, control.Height);
                    path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                    path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                    path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                    control.Region = new Region(path);
                }
            }
            catch
            {
                // ignore region errors on tiny sizes
            }
        }
    }
}