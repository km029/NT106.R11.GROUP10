using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    // Cột trái Messenger: tiêu đề, ô tìm kiếm, nút menu (lưu trữ), danh sách đoạn chat.
    public partial class MessengerSidebarControl : UserControl
    {
        private const string SearchPlaceholder = "Tìm kiếm trên Messenger";

        internal event EventHandler SearchTextChanged;
        internal event EventHandler ArchiveToggled;

        internal FlowLayoutPanel Conversations { get { return flpConversations; } }

        // Tỉ lệ phóng to thực tế của nội dung sidebar (do AutoScaleMode.Font + DPI).
        // lblTitle được đặt ở x = 16 trong Designer nên có thể dùng làm mốc đo.
        internal float DesignScale
        {
            get
            {
                if (lblTitle == null || lblTitle.Left <= 0) return 1f;
                return Math.Max(1f, lblTitle.Left / 16f);
            }
        }

        internal string SearchText
        {
            get
            {
                string text = txtSearch.Text ?? "";
                return string.Equals(text, SearchPlaceholder, StringComparison.Ordinal) ? "" : text;
            }
        }

        public MessengerSidebarControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            txtSearch.Text = SearchPlaceholder;
            txtSearch.ForeColor = ColorTranslator.FromHtml("#65676B");

            pnlSearch.Resize += (s, e) => ApplyRoundedRegion(pnlSearch, 18);
            btnMenu.Resize += (s, e) => ApplyRoundedRegion(btnMenu, 12);
            this.HandleCreated += (s, e) =>
            {
                ApplyRoundedRegion(pnlSearch, 18);
                ApplyRoundedRegion(btnMenu, 12);
            };
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (string.Equals(txtSearch.Text, SearchPlaceholder, StringComparison.Ordinal))
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = ColorTranslator.FromHtml("#050505");
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = SearchPlaceholder;
                txtSearch.ForeColor = ColorTranslator.FromHtml("#65676B");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchTextChanged?.Invoke(this, EventArgs.Empty);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            cmsSidebar.Show(btnMenu, new Point(btnMenu.Width - cmsSidebar.Width, btnMenu.Height + 4));
        }

        private void mnuArchiveView_Click(object sender, EventArgs e)
        {
            ArchiveToggled?.Invoke(this, EventArgs.Empty);
        }

        internal void SetArchiveMode(bool archived)
        {
            mnuArchiveView.Text = archived ? "Tất cả đoạn chat" : "Lưu trữ";
            lblSub.Text = archived ? "Các đoạn chat đã lưu trữ" : "Trò chuyện với bạn bè của bạn";
        }

        internal void ShowEmptyList(string text)
        {
            lblEmptyList.Text = text;
            lblEmptyList.Visible = true;
            lblEmptyList.BringToFront();
            flpConversations.Visible = false;
        }

        internal void HideEmptyList()
        {
            lblEmptyList.Visible = false;
            flpConversations.Visible = true;
            flpConversations.BringToFront();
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
