using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    // Cột trái Messenger: tiêu đề, ô tìm kiếm, nút menu (lưu trữ), danh sách đoạn chat.
    public partial class MessengerSidebarControl : UserControl
    {
        private const string PlaceholderText = "Tìm kiếm";
        private bool _isPlaceholder = true;

        internal event EventHandler SearchTextChanged;
        internal event EventHandler ArchiveToggled;

        internal FlowLayoutPanel Conversations { get { return flpConversations; } }

        // Tỉ lệ phóng to thực tế của nội dung sidebar (dùng khi cần tính layout).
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
                if (_isPlaceholder) return "";
                string text = txtSearch.Text ?? "";
                return string.Equals(text, PlaceholderText, StringComparison.Ordinal) ? "" : text.Trim();
            }
        }

        public MessengerSidebarControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            _isPlaceholder = true;

            // Đồng bộ chữ gợi ý và màu sắc ngay khi khởi tạo (giống SearchControl).
            txtSearch.Text = PlaceholderText;
            txtSearch.ForeColor = Color.Gray;

            // Bo tròn 4 góc thanh tìm kiếm ngay khi khởi tạo.
            ApplyRoundedRegion(pnlSearch, 18);

            // Cập nhật lại vùng bo góc thanh tìm kiếm khi kích thước thay đổi.
            pnlSearch.Resize += (s, e) => ApplyRoundedRegion(pnlSearch, 18);
            btnMenu.Resize += (s, e) => ApplyRoundedRegion(btnMenu, 12);
            this.HandleCreated += (s, e) =>
            {
                ApplyRoundedRegion(pnlSearch, 18);
                ApplyRoundedRegion(btnMenu, 12);
            };
        }

        // Xóa chữ gợi ý màu xám khi người dùng bấm vào ô tìm kiếm.
        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (_isPlaceholder || txtSearch.Text == PlaceholderText)
            {
                _isPlaceholder = false;
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        // Khôi phục chữ gợi ý nếu người dùng rời khỏi ô tìm kiếm mà chưa nhập gì.
        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                _isPlaceholder = true;
                txtSearch.Text = PlaceholderText;
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private int _searchVersion;

        // Đặt lại đồng hồ đếm 500ms mỗi khi người dùng gõ phím mới (giống SearchControl).
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_isPlaceholder)
                return;

            Delay.Stop();
            _searchVersion++; // hủy phiên tìm kiếm đang chờ

            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                SetStatus("");
                SearchTextChanged?.Invoke(this, EventArgs.Empty);
                return;
            }

            SetStatus("Đang gõ...");
            Delay.Start();
        }

        // Gửi yêu cầu tìm kiếm sau khi người dùng ngừng gõ đủ 500ms.
        private async void DebounceTimer_Tick(object sender, EventArgs e)
        {
            Delay.Stop();
            await PerformSearchAsync();
        }

        // Lọc danh sách bạn bè/đoạn chat theo từ khóa (local, không gọi Supabase).
        private async Task PerformSearchAsync()
        {
            if (_isPlaceholder)
                return;

            string keyword = (txtSearch.Text ?? "").Trim();
            if (string.IsNullOrEmpty(keyword) || txtSearch.ForeColor == Color.Gray)
                return;

            int version = ++_searchVersion;
            SetStatus("Đang tìm kiếm...");

            // Cho UI kịp hiển thị trạng thái "Đang tìm kiếm..." rồi mới lọc.
            await Task.Delay(350);
            if (version != _searchVersion) return;
            if (_isPlaceholder) return;

            string current = (txtSearch.Text ?? "").Trim();
            if (!string.Equals(current, keyword, StringComparison.Ordinal)) return;

            SearchTextChanged?.Invoke(this, EventArgs.Empty);
        }

        internal void SetStatus(string text)
        {
            if (lblStatus == null) return;
            lblStatus.Text = text ?? "";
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
