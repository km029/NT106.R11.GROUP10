using System;
using System.Drawing;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    // Trạng thái trống của khung chat (chưa chọn chat / chưa có tin nhắn).
    public partial class ChatEmptyStateControl : UserControl
    {
        public ChatEmptyStateControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Resize += (s, e) => CenterContent();
            CenterContent();
        }

        internal void SetContent(string title, string subtitle)
        {
            lblTitle.Text = title ?? "";
            lblSubtitle.Text = subtitle ?? "";
            CenterContent();
        }

        private void CenterContent()
        {
            if (lblIcon == null || lblTitle == null || lblSubtitle == null) return;

            int width = this.ClientSize.Width;
            int height = this.ClientSize.Height;
            if (width <= 0 || height <= 0) return;

            int centerX = width / 2;
            int maxTextWidth = Math.Max(160, width - 48);

            // Cho phép tiêu đề xuống dòng khi khung hẹp thay vì bị cắt hai bên.
            lblTitle.MaximumSize = new Size(maxTextWidth, 0);

            int subWidth = Math.Min(maxTextWidth, Math.Max(240, (int)Math.Round(360f * Math.Max(1f, width / 741f))));
            lblSubtitle.Width = subWidth;
            lblSubtitle.Height = Math.Max(
                lblSubtitle.Font.Height + 6,
                TextRenderer.MeasureText(
                    lblSubtitle.Text,
                    lblSubtitle.Font,
                    new Size(subWidth, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height + 6);

            // Xếp cả khối (icon + tiêu đề + mô tả) vào giữa khung theo chiều dọc.
            int iconH = lblIcon.Height;
            int titleH = lblTitle.Height;
            int subH = lblSubtitle.Height;
            int gap1 = Math.Max(10, iconH / 5);
            int gap2 = Math.Max(6, titleH / 4);
            int total = iconH + gap1 + titleH + gap2 + subH;

            int top = Math.Max(12, (height - total) / 2);

            lblIcon.Left = centerX - lblIcon.Width / 2;
            lblIcon.Top = top;

            lblTitle.Left = centerX - lblTitle.Width / 2;
            lblTitle.Top = top + iconH + gap1;

            lblSubtitle.Left = centerX - subWidth / 2;
            lblSubtitle.Top = lblTitle.Top + titleH + gap2;
        }
    }
}
