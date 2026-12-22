using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class MessageBubbleControl : UserControl
    {
        public string MessageId { get; private set; }
        public bool IsMine { get; private set; }
        public bool IsSeen { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public event Action<MessageBubbleControl> RecallRequested;

        private static readonly Color MyBubbleColor = ColorTranslator.FromHtml("#3797F0");
        private static readonly Color OtherBubbleColor = ColorTranslator.FromHtml("#EFEFEF");
        private const int BubbleRadius = 18;
        private const int MaxBubbleWidth = 300;

        public MessageBubbleControl()
        {
            InitializeComponent();
            this.Margin = new Padding(0, 2, 0, 2);
            this.Resize += (s, e) => UpdateLayout();
        }

        public void BindData(
            string messageId,
            string content,
            bool isMine,
            bool isSeen,
            DateTime createdAt,
            int containerWidth,
            bool showStatus = false)
        {
            MessageId = messageId;
            IsMine = isMine;
            IsSeen = isSeen;
            CreatedAt = createdAt;

            lblText.Text = content ?? "";
            lblText.ForeColor = isMine ? Color.White : Color.FromArgb(38, 38, 38);

            // Chỉ tin của mình mới hiện menu chuột phải "Thu hồi"
            pnlBubble.ContextMenuStrip = isMine ? cmsMessage : null;
            lblText.ContextMenuStrip = isMine ? cmsMessage : null;

            lblStatus.Visible = isMine && showStatus;
            if (lblStatus.Visible)
                lblStatus.Text = isSeen ? "Đã xem" : "Đã gửi";

            this.Width = Math.Max(200, containerWidth);
            UpdateLayout();
        }

        public void UpdateStatus(bool showStatus, bool isSeen)
        {
            IsSeen = isSeen;
            lblStatus.Visible = IsMine && showStatus;
            if (lblStatus.Visible)
                lblStatus.Text = isSeen ? "Đã xem" : "Đã gửi";

            UpdateLayout();
        }

        private void UpdateLayout()
        {
            Size textSize = TextRenderer.MeasureText(
                lblText.Text,
                lblText.Font,
                new Size(MaxBubbleWidth - 24, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);

            int bubbleW = Math.Max(40, Math.Min(MaxBubbleWidth, textSize.Width + 24));
            int bubbleH = Math.Max(34, textSize.Height + 16);

            pnlBubble.Size = new Size(bubbleW, bubbleH);
            lblText.Location = new Point(12, 8);

            int sideMargin = 10;
            pnlBubble.Location = IsMine
                ? new Point(this.Width - bubbleW - sideMargin, 2)
                : new Point(sideMargin, 2);

            int totalHeight = pnlBubble.Bottom + 2;

            if (lblStatus.Visible)
            {
                lblStatus.Location = new Point(
                    this.Width - lblStatus.PreferredWidth - sideMargin - 4,
                    pnlBubble.Bottom + 2);
                totalHeight = lblStatus.Bottom + 2;
            }

            this.Height = totalHeight;
            pnlBubble.Invalidate();
        }

        private void pnlBubble_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5f, 0.5f, pnlBubble.Width - 1.5f, pnlBubble.Height - 1.5f);
            float r = Math.Min(BubbleRadius, Math.Min(rect.Width, rect.Height) / 2f);

            using (GraphicsPath path = CreateRoundedPath(rect, r))
            using (var brush = new SolidBrush(IsMine ? MyBubbleColor : OtherBubbleColor))
            {
                e.Graphics.FillPath(brush, path);
            }
        }

        private void itemRecall_Click(object sender, EventArgs e)
        {
            RecallRequested?.Invoke(this);
        }

        private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
        {
            float d = radius * 2f;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}