using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class MessengerControl : UserControl
    {
        private ChatBoxControl _activeChatBox;
        private bool _isSearching = false; // Cờ kiểm soát trạng thái tìm kiếm tránh trigger lặp

        public MessengerControl()
        {
            InitializeComponent();
            SetupMessengerUI();
        }

        private void SetupMessengerUI()
        {
            // Lấy và gán thông tin người dùng hiện tại khi chạy ứng dụng
            if (UserSession.DisplayName != null && !string.IsNullOrEmpty(UserSession.DisplayName))
                lblDisplayname.Text = UserSession.DisplayName;

            if (UserSession.Username != null && !string.IsNullOrEmpty(UserSession.Username))
                lblUsername.Text = UserSession.Username.StartsWith("@")
                    ? UserSession.Username
                    : "@" + UserSession.Username;

            // Bo tròn thanh tìm kiếm hình viên thuốc
            ApplyRoundedRegion(pnlSearchBox, pnlSearchBox.Height / 2);
            pnlSearchBox.Resize += (s, e) => ApplyRoundedRegion(pnlSearchBox, pnlSearchBox.Height / 2);

            // Đảm bảo btnBack nằm phía trước và ẩn lúc đầu
            btnBack.Visible = false;
            btnBack.BringToFront();

            // Cấu hình nút quay lại (Back)
            btnBack.Text = "";
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(230, 230, 230);
            ApplyRoundedRegion(btnBack, btnBack.Width / 2);

            btnBack.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(Color.FromArgb(38, 38, 38), 2.2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Round;

                    int cx = btnBack.Width / 2;
                    int cy = btnBack.Height / 2;

                    e.Graphics.DrawLines(pen, new Point[]
                    {
                        new Point(cx + 3, cy - 7),
                        new Point(cx - 4, cy),
                        new Point(cx + 3, cy + 7)
                    });
                }
            };

            Action activateSearch = () =>
            {
                if (_isSearching) return;
                _isSearching = true;

                if (txtSearch.Text == "Search")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }

                btnBack.Visible = true;
                btnBack.BringToFront();
                pnlSearchBox.Location = new Point(46, pnlSearchBox.Top);
                pnlSearchBox.Width = 238;
                txtSearch.Focus();
            };

            // Kích hoạt khi tab vào, click vào ô chữ hoặc click vào vùng nền thanh tìm kiếm
            txtSearch.Enter += (s, e) => activateSearch();
            txtSearch.Click += (s, e) => activateSearch();
            pnlSearchBox.Click += (s, e) => activateSearch();

            // Xử lý nút quay lại
            btnBack.Click += (s, e) =>
            {
                // Chuyển Focus sang nhãn tiêu đề TRƯỚC để tránh WinForms tự focus ngược lại txtSearch
                lblDisplayname.Focus();

                btnBack.Visible = false;
                txtSearch.Text = "Search";
                txtSearch.ForeColor = Color.Gray;
                txtSearch.SelectionLength = 0; // Hủy bôi đen chữ

                pnlSearchBox.Location = new Point(16, pnlSearchBox.Top);
                pnlSearchBox.Width = 268;

                FilterContacts("");
                _isSearching = false;
            };

            // Sự kiện thay đổi nội dung tìm kiếm
            txtSearch.TextChanged += (s, e) =>
            {
                if (txtSearch.Text == "Search") return;
                FilterContacts(txtSearch.Text.Trim());
            };

            // Căn giữa cụm màn hình chờ mặc định
            if (pnlEmptyState != null && pnlEmptyCenter != null)
            {
                pnlEmptyState.Resize += (s, e) => CenterEmptyPanel();
                CenterEmptyPanel();
            }
        }

        private void CenterEmptyPanel()
        {
            pnlEmptyCenter.Left = (pnlEmptyState.Width - pnlEmptyCenter.Width) / 2;
            pnlEmptyCenter.Top = (pnlEmptyState.Height - pnlEmptyCenter.Height) / 2;
        }

        public void SetCurrentUsername(string username)
        {
            lblDisplayname.Text = username;
        }

        private void FilterContacts(string keyword)
        {
            string kw = keyword.ToLower().Trim();
            flpLienHe.SuspendLayout(); // Tạm ngưng vẽ giao diện để tránh giật lag khi lọc
            try
            {
                foreach (Control item in flpLienHe.Controls)
                {
                    if (string.IsNullOrEmpty(kw))
                    {
                        item.Visible = true;
                    }
                    else
                    {
                        string searchData = (item.Tag?.ToString() ?? item.Text ?? "").ToLower();
                        item.Visible = searchData.Contains(kw);
                    }
                }
            }
            finally
            {
                flpLienHe.ResumeLayout();
            }
        }

        public void ShowChatBox(ChatBoxControl chatBox)
        {
            _activeChatBox = chatBox;

            if (pnlEmptyState != null)
                pnlEmptyState.Visible = false;

            chatBox.Dock = DockStyle.Fill;
            if (!pnlNhanTin.Controls.Contains(chatBox))
                pnlNhanTin.Controls.Add(chatBox);

            chatBox.Visible = true;
            chatBox.BringToFront();
        }

        public static void ApplyRoundedRegion(Control ctrl, int radius)
        {
            if (ctrl == null || ctrl.Width <= 0 || ctrl.Height <= 0 || radius <= 0) return;
            try
            {
                GraphicsPath path = new GraphicsPath();
                int d = radius * 2;
                if (d > ctrl.Width) d = ctrl.Width;
                if (d > ctrl.Height) d = ctrl.Height;

                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(ctrl.Width - d, 0, d, d, 270, 90);
                path.AddArc(ctrl.Width - d, ctrl.Height - d, d, d, 0, 90);
                path.AddArc(0, ctrl.Height - d, d, d, 90, 90);
                path.CloseFigure();
                ctrl.Region = new Region(path);
            }
            catch { }
        }
    }
}